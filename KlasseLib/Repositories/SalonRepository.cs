using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;

namespace KlasseLib.Repositories
{
    // Henter og gemmer salonens oplysninger og åbningstider i SQL
    public class SalonRepository
    {
        private readonly DatabaseConnection _databaseConnection;

        public SalonRepository(DatabaseConnection databaseConnection)
        {
            _databaseConnection = databaseConnection;
        }

        // Henter adresse, telefon og åbningstider
        public Salon GetSalon()
        {
            Salon salon = new Salon("", "");

            using (SqlConnection connection = _databaseConnection.GetConnection())
            {
                connection.Open();

                string sql = "SELECT Adresse, Telefon FROM Salon WHERE SalonId = 1";

                using (SqlCommand command = new SqlCommand(sql, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        salon.Adresse = reader.GetString(0);
                        salon.Telefon = reader.GetString(1);
                    }
                }
            }

            salon.Aabningstider = GetAabningstider();
            return salon;
        }

        // Henter åbningstiderne fra mandag til søndag
        public List<Aabningstid> GetAabningstider()
        {
            List<Aabningstid> aabningstider = new List<Aabningstid>();

            using (SqlConnection connection = _databaseConnection.GetConnection())
            {
                connection.Open();

                string sql = @"SELECT AabningstidId, Dag, Aabner, Lukker, ErLukket
                               FROM Aabningstid
                               ORDER BY AabningstidId";

                using (SqlCommand command = new SqlCommand(sql, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Aabningstid aabningstid = new Aabningstid();
                        aabningstid.AabningstidId = reader.GetInt32(0);
                        aabningstid.Dag = reader.GetString(1);
                        aabningstid.Aabner = reader.GetTimeSpan(2);
                        aabningstid.Lukker = reader.GetTimeSpan(3);
                        aabningstid.ErLukket = reader.GetBoolean(4);

                        aabningstider.Add(aabningstid);
                    }
                }
            }

            return aabningstider;
        }

        // Finder åbningstiden for en bestemt dato
        public Aabningstid? GetForDato(DateOnly dato)
        {
            // I C# er søndag 0, men i databasen er søndag 7
            int dagNummer = (int)dato.DayOfWeek;
            if (dagNummer == 0)
            {
                dagNummer = 7;
            }

            foreach (Aabningstid aabningstid in GetAabningstider())
            {
                if (aabningstid.AabningstidId == dagNummer)
                {
                    return aabningstid;
                }
            }

            return null;
        }

        // Gemmer nye tider for en ugedag
        public bool UpdateAabningstid(Aabningstid item)
        {
            using (SqlConnection connection = _databaseConnection.GetConnection())
            {
                connection.Open();

                string sql = @"UPDATE Aabningstid
                               SET Aabner = @Aabner,
                                   Lukker = @Lukker,
                                   ErLukket = @ErLukket
                               WHERE AabningstidId = @Id";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Id", item.AabningstidId);
                    command.Parameters.AddWithValue("@Aabner", item.Aabner);
                    command.Parameters.AddWithValue("@Lukker", item.Lukker);
                    command.Parameters.AddWithValue("@ErLukket", item.ErLukket);

                    return command.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}
