using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using KlasseLib;

namespace KlasseLib.Repositories
{
    public class BookingRepository
    {
        private readonly DatabaseConnection _databaseConnection;

        // Bruges til at finde åbningstiderne
        private readonly SalonRepository _salonRepository;

        // Constructor
        public BookingRepository(DatabaseConnection databaseConnection, SalonRepository salonRepository)
        {
            _databaseConnection = databaseConnection;
            _salonRepository = salonRepository;
        }

        // Henter alle bookinger
        public List<Booking> GetAll()
        {
            List<Booking> bookinger = new List<Booking>();

            using (SqlConnection forbindelse = _databaseConnection.GetConnection())
            {
                forbindelse.Open();

                string sql = @"
                    SELECT BookingId, Dato, StartTid, SlutTid,
                           Status, KundeId, FrisoerId, BehandlingId
                    FROM Booking
                    ORDER BY StartTid";

                using (SqlCommand command = new SqlCommand(sql, forbindelse))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        bookinger.Add(HentBookingFraReader(reader));
                    }
                }
            }

            return bookinger;
        }

        // Henter en booking ud fra id
        public Booking? GetById(int id)
        {
            using (SqlConnection forbindelse = _databaseConnection.GetConnection())
            {
                forbindelse.Open();

                string sql = @"
                    SELECT BookingId, Dato, StartTid, SlutTid,
                           Status, KundeId, FrisoerId, BehandlingId
                    FROM Booking
                    WHERE BookingId = @Id";

                using (SqlCommand command = new SqlCommand(sql, forbindelse))
                {
                    command.Parameters.AddWithValue("@Id", id);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return HentBookingFraReader(reader);
                        }
                    }
                }
            }

            return null;
        }

        // Henter en kundes kommende bookinger
        public List<Booking> GetKommendeForKunde(int kundeId, DateTime nu)
        {
            List<Booking> bookinger = new List<Booking>();

            using (SqlConnection forbindelse = _databaseConnection.GetConnection())
            {
                forbindelse.Open();

                string sql = @"
                    SELECT BookingId, Dato, StartTid, SlutTid,
                           Status, KundeId, FrisoerId, BehandlingId
                    FROM Booking
                    WHERE KundeId = @KundeId
                    AND LTRIM(RTRIM(Status)) <> @Aflyst
                    AND StartTid >= @Nu
                    ORDER BY StartTid";

                using (SqlCommand command = new SqlCommand(sql, forbindelse))
                {
                    command.Parameters.AddWithValue("@KundeId", kundeId);
                    command.Parameters.AddWithValue("@Aflyst", Booking.StatusAflyst);
                    command.Parameters.AddWithValue("@Nu", nu);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            bookinger.Add(HentBookingFraReader(reader));
                        }
                    }
                }
            }

            return bookinger;
        }

        // Henter en frisørs bookinger på en bestemt dag
        public List<Booking> GetForFrisoerPaaDag(int frisoerId, DateOnly dato)
        {
            List<Booking> bookinger = new List<Booking>();

            using (SqlConnection forbindelse = _databaseConnection.GetConnection())
            {
                forbindelse.Open();

                string sql = @"
                    SELECT BookingId, Dato, StartTid, SlutTid,
                           Status, KundeId, FrisoerId, BehandlingId
                    FROM Booking
                    WHERE FrisoerId = @FrisoerId
                    AND Dato = @Dato
                    AND LTRIM(RTRIM(Status)) <> @Aflyst
                    ORDER BY StartTid";

                using (SqlCommand command = new SqlCommand(sql, forbindelse))
                {
                    command.Parameters.AddWithValue("@FrisoerId", frisoerId);
                    command.Parameters.AddWithValue(
                        "@Dato", dato.ToDateTime(TimeOnly.MinValue));
                    command.Parameters.AddWithValue("@Aflyst", Booking.StatusAflyst);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            bookinger.Add(HentBookingFraReader(reader));
                        }
                    }
                }
            }

            return bookinger;
        }

        // Henter alle aktive bookinger, eventuelt kun for én frisør
        public List<Booking> GetAlleAktive(int? frisoerId)
        {
            List<Booking> bookinger = new List<Booking>();

            using (SqlConnection forbindelse = _databaseConnection.GetConnection())
            {
                forbindelse.Open();

                string sql = @"
                    SELECT BookingId, Dato, StartTid, SlutTid,
                           Status, KundeId, FrisoerId, BehandlingId
                    FROM Booking
                    WHERE LTRIM(RTRIM(Status)) <> @Aflyst
                    AND (@FrisoerId IS NULL OR FrisoerId = @FrisoerId)
                    ORDER BY StartTid";

                using (SqlCommand command = new SqlCommand(sql, forbindelse))
                {
                    command.Parameters.AddWithValue("@Aflyst", Booking.StatusAflyst);
                    command.Parameters.AddWithValue(
                        "@FrisoerId", (object?)frisoerId ?? DBNull.Value);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            bookinger.Add(HentBookingFraReader(reader));
                        }
                    }
                }
            }

            return bookinger;
        }

        // Kontrollerer om frisøren er ledig
        public bool ErLedig(
            int frisoerId,
            DateTime start,
            DateTime slut,
            int? ignorerBookingId = null)
        {
            using (SqlConnection forbindelse = _databaseConnection.GetConnection())
            {
                forbindelse.Open();

                return ErLedigUdenLaas(
                    forbindelse, null, frisoerId, start, slut, ignorerBookingId);
            }
        }

        // Finder ledige tider inden for dagens åbningstid
        public List<DateTime> LedigeTider(
            int frisoerId,
            DateOnly dato,
            int varighedMinutter,
            DateTime nu,
            int ignorerBookingId)
        {
            List<DateTime> tider = new List<DateTime>();

            // Henter dagens åbningstid fra databasen
            Aabningstid? aabningstid = _salonRepository.GetForDato(dato);

            if (aabningstid == null || aabningstid.ErLukket)
            {
                return tider;
            }

            DateTime aabningstidspunkt = dato.ToDateTime(TimeOnly.MinValue).Add(aabningstid.Aabner);
            DateTime lukketid = dato.ToDateTime(TimeOnly.MinValue).Add(aabningstid.Lukker);

            // Går en time frem ad gangen, indtil salonen lukker
            for (DateTime start = aabningstidspunkt; start < lukketid; start = start.AddHours(1))
            {
                DateTime slut = start.AddMinutes(varighedMinutter);

                bool erIFremtiden = start > nu;
                bool naarAtBliveFaerdig = slut <= lukketid;

                bool erLedig = ErLedig(
                    frisoerId,
                    start,
                    slut,
                    ignorerBookingId == 0 ? null : ignorerBookingId);

                if (erIFremtiden && naarAtBliveFaerdig && erLedig)
                {
                    tider.Add(start);
                }
            }

            return tider;
        }

        // Opretter en booking hvis tidspunktet er ledigt
        public Booking? Book(
            int kundeId,
            int frisoerId,
            int behandlingId,
            DateTime start,
            DateTime slut)
        {
            using (SqlConnection forbindelse = _databaseConnection.GetConnection())
            {
                forbindelse.Open();

                using (SqlTransaction transaktion =
                    forbindelse.BeginTransaction(System.Data.IsolationLevel.Serializable))
                {
                    try
                    {
                        // Kontrollerer om frisøren er ledig
                        bool ledig = ErLedigUdenLaas(
                            forbindelse, transaktion,
                            frisoerId, start, slut, null);

                        if (!ledig)
                        {
                            transaktion.Rollback();
                            return null;
                        }

                        // Finder næste booking-id
                        string idSql = @"
                            SELECT ISNULL(MAX(BookingId), 0) + 1
                            FROM Booking";

                        int id;

                        using (SqlCommand idCommand =
                            new SqlCommand(idSql, forbindelse, transaktion))
                        {
                            id = (int)idCommand.ExecuteScalar();
                        }

                        Booking booking = new Booking(
                            id, kundeId, frisoerId, behandlingId, start, slut);

                        string sql = @"
                            INSERT INTO Booking
                            (BookingId, KundeId, FrisoerId, BehandlingId,
                             Dato, StartTid, SlutTid, Status)
                            VALUES
                            (@BookingId, @KundeId, @FrisoerId, @BehandlingId,
                             @Dato, @StartTid, @SlutTid, @Status)";

                        using (SqlCommand command =
                            new SqlCommand(sql, forbindelse, transaktion))
                        {
                            TilfoejBookingParametre(command, booking);
                            command.ExecuteNonQuery();
                        }

                        transaktion.Commit();

                        return booking;
                    }
                    catch
                    {
                        transaktion.Rollback();
                        throw;
                    }
                }
            }
        }

        // Flytter en eksisterende booking
        public bool Flyt(
            int bookingId,
            int frisoerId,
            int behandlingId,
            DateTime start,
            DateTime slut)
        {
            using (SqlConnection forbindelse = _databaseConnection.GetConnection())
            {
                forbindelse.Open();

                using (SqlTransaction transaktion =
                    forbindelse.BeginTransaction(System.Data.IsolationLevel.Serializable))
                {
                    try
                    {
                        Booking? booking = HentBookingMedForbindelse(
                            forbindelse, transaktion, bookingId);

                        if (booking == null || !booking.ErAktiv)
                        {
                            transaktion.Rollback();
                            return false;
                        }

                        bool ledig = ErLedigUdenLaas(
                            forbindelse, transaktion,
                            frisoerId, start, slut, bookingId);

                        if (!ledig)
                        {
                            transaktion.Rollback();
                            return false;
                        }

                        string sql = @"
                            UPDATE Booking
                            SET FrisoerId = @FrisoerId,
                                BehandlingId = @BehandlingId,
                                Dato = @Dato,
                                StartTid = @StartTid,
                                SlutTid = @SlutTid
                            WHERE BookingId = @BookingId";

                        using (SqlCommand command =
                            new SqlCommand(sql, forbindelse, transaktion))
                        {
                            command.Parameters.AddWithValue("@FrisoerId", frisoerId);
                            command.Parameters.AddWithValue("@BehandlingId", behandlingId);
                            command.Parameters.AddWithValue(
                                "@Dato", start.Date);
                            command.Parameters.AddWithValue("@StartTid", start);
                            command.Parameters.AddWithValue("@SlutTid", slut);
                            command.Parameters.AddWithValue("@BookingId", bookingId);

                            int antal = command.ExecuteNonQuery();

                            transaktion.Commit();
                            return antal > 0;
                        }
                    }
                    catch
                    {
                        transaktion.Rollback();
                        throw;
                    }
                }
            }
        }

        // Aflyser en booking
        public bool Aflys(int bookingId)
        {
            using (SqlConnection forbindelse = _databaseConnection.GetConnection())
            {
                forbindelse.Open();

                string sql = @"
                    UPDATE Booking
                    SET Status = @Status
                    WHERE BookingId = @BookingId
                    AND LTRIM(RTRIM(Status)) <> @Aflyst";

                using (SqlCommand command = new SqlCommand(sql, forbindelse))
                {
                    command.Parameters.AddWithValue(
                        "@Status", Booking.StatusAflyst);
                    command.Parameters.AddWithValue("@BookingId", bookingId);
                    command.Parameters.AddWithValue(
                        "@Aflyst", Booking.StatusAflyst);

                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        // Tilføjer en booking
        public void Add(Booking item)
        {
            using (SqlConnection forbindelse = _databaseConnection.GetConnection())
            {
                forbindelse.Open();

                string sql = @"
                    INSERT INTO Booking
                    (BookingId, KundeId, FrisoerId, BehandlingId,
                     Dato, StartTid, SlutTid, Status)
                    VALUES
                    (@BookingId, @KundeId, @FrisoerId, @BehandlingId,
                     @Dato, @StartTid, @SlutTid, @Status)";

                using (SqlCommand command = new SqlCommand(sql, forbindelse))
                {
                    TilfoejBookingParametre(command, item);
                    command.ExecuteNonQuery();
                }
            }
        }

        // Opdaterer en booking
        public bool Update(Booking item)
        {
            using (SqlConnection forbindelse = _databaseConnection.GetConnection())
            {
                forbindelse.Open();

                string sql = @"
                    UPDATE Booking
                    SET KundeId = @KundeId,
                        FrisoerId = @FrisoerId,
                        BehandlingId = @BehandlingId,
                        Dato = @Dato,
                        StartTid = @StartTid,
                        SlutTid = @SlutTid,
                        Status = @Status
                    WHERE BookingId = @BookingId";

                using (SqlCommand command = new SqlCommand(sql, forbindelse))
                {
                    TilfoejBookingParametre(command, item);
                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        // Sletter en booking
        public bool Delete(int id)
        {
            using (SqlConnection forbindelse = _databaseConnection.GetConnection())
            {
                forbindelse.Open();

                string sql = "DELETE FROM Booking WHERE BookingId = @Id";

                using (SqlCommand command = new SqlCommand(sql, forbindelse))
                {
                    command.Parameters.AddWithValue("@Id", id);
                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        // Er behandlingen brugt i en booking? (også gamle og aflyste)
        public bool BehandlingHarBookinger(int behandlingId)
        {
            foreach (Booking booking in GetAll())
            {
                if (booking.BehandlingId == behandlingId)
                {
                    return true;
                }
            }
            return false;
        }

        // Har frisøren bookinger? (også gamle og aflyste)
        public bool FrisoerHarBookinger(int frisoerId)
        {
            foreach (Booking booking in GetAll())
            {
                if (booking.FrisoerId == frisoerId)
                {
                    return true;
                }
            }
            return false;
        }

        // Hjælpemetode: læser en booking fra SQL
        private Booking HentBookingFraReader(SqlDataReader reader)
        {
            int id = reader.GetInt32(0);
            DateOnly dato = DateOnly.FromDateTime(reader.GetDateTime(1));
            DateTime start = reader.GetDateTime(2);
            DateTime slut = reader.GetDateTime(3);
            string status = reader.GetString(4).Trim();
            int kundeId = reader.GetInt32(5);
            int frisoerId = reader.GetInt32(6);
            int behandlingId = reader.GetInt32(7);

            Booking booking = new Booking(
                id, kundeId, frisoerId, behandlingId, start, slut);

            booking.Dato = dato;
            booking.Status = status;

            return booking;
        }

        // Hjælpemetode: finder en booking med en eksisterende SQL-forbindelse
        private Booking? HentBookingMedForbindelse(
            SqlConnection forbindelse,
            SqlTransaction transaktion,
            int bookingId)
        {
            string sql = @"
                SELECT BookingId, Dato, StartTid, SlutTid,
                       Status, KundeId, FrisoerId, BehandlingId
                FROM Booking
                WHERE BookingId = @Id";

            using (SqlCommand command =
                new SqlCommand(sql, forbindelse, transaktion))
            {
                command.Parameters.AddWithValue("@Id", bookingId);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return HentBookingFraReader(reader);
                    }
                }
            }

            return null;
        }

        // Hjælpemetode: kontrollerer om frisøren har en overlappende booking
        private bool ErLedigUdenLaas(
            SqlConnection forbindelse,
            SqlTransaction? transaktion,
            int frisoerId,
            DateTime start,
            DateTime slut,
            int? ignorerBookingId)
        {
            string sql = @"
                SELECT COUNT(*)
                FROM Booking
                WHERE FrisoerId = @FrisoerId
                AND LTRIM(RTRIM(Status)) <> @Aflyst
                AND StartTid < @Slut
                AND SlutTid > @Start
                AND (@IgnorerId IS NULL OR BookingId <> @IgnorerId)";

            using (SqlCommand command =
                new SqlCommand(sql, forbindelse, transaktion))
            {
                command.Parameters.AddWithValue("@FrisoerId", frisoerId);
                command.Parameters.AddWithValue("@Aflyst", Booking.StatusAflyst);
                command.Parameters.AddWithValue("@Start", start);
                command.Parameters.AddWithValue("@Slut", slut);
                command.Parameters.AddWithValue(
                    "@IgnorerId", (object?)ignorerBookingId ?? DBNull.Value);

                int antal = (int)command.ExecuteScalar();

                return antal == 0;
            }
        }

        // Hjælpemetode: tilføjer parametre til SQL-kommandoen
        private void TilfoejBookingParametre(
            SqlCommand command, Booking booking)
        {
            command.Parameters.AddWithValue("@BookingId", booking.BookingId);
            command.Parameters.AddWithValue("@KundeId", booking.KundeId);
            command.Parameters.AddWithValue("@FrisoerId", booking.FrisoerId);
            command.Parameters.AddWithValue("@BehandlingId", booking.BehandlingId);
            command.Parameters.AddWithValue("@Dato",
                booking.Dato.ToDateTime(TimeOnly.MinValue));
            command.Parameters.AddWithValue("@StartTid", booking.StartTid);
            command.Parameters.AddWithValue("@SlutTid", booking.SlutTid);
            command.Parameters.AddWithValue("@Status", booking.Status);
        }
    }
}
