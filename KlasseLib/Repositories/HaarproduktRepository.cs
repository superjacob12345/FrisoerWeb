using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using KlasseLib;

namespace KlasseLib.Repositories
{
    public class HaarproduktRepository
    {
        private readonly DatabaseConnection _databaseConnection;

        public HaarproduktRepository(DatabaseConnection databaseConnection)
        {
            _databaseConnection = databaseConnection;
        }

        // READ - Henter alle hårprodukter fra SQL
        public List<Haarprodukter> GetAll()
        {
            List<Haarprodukter> produkter = new List<Haarprodukter>();

            using (SqlConnection connection = _databaseConnection.GetConnection())
            {
                connection.Open();

                string sql = @"SELECT ProduktID, ProduktNavn, Beskrivelse,
                                      ProduktPris, LagerBeholdning, Billede
                               FROM Haarprodukter";

                using (SqlCommand command = new SqlCommand(sql, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        produkter.Add(new Haarprodukter(
                            reader.GetInt32(0),
                            reader.GetString(1).Trim(),
                            reader.GetString(2),
                            reader.GetInt32(3),
                            reader.GetInt32(4),
                            reader.IsDBNull(5) ? null : reader.GetString(5)
                        ));
                    }
                }
            }

            return produkter;
        }

        // READ - Henter ét produkt ud fra ID
        public Haarprodukter? GetById(int id)
        {
            using (SqlConnection connection = _databaseConnection.GetConnection())
            {
                connection.Open();

                string sql = @"SELECT ProduktID, ProduktNavn, Beskrivelse,
                                      ProduktPris, LagerBeholdning, Billede
                               FROM Haarprodukter
                               WHERE ProduktID = @Id";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Haarprodukter(
                                reader.GetInt32(0),
                                reader.GetString(1).Trim(),
                                reader.GetString(2),
                                reader.GetInt32(3),
                                reader.GetInt32(4),
                                reader.IsDBNull(5) ? null : reader.GetString(5)
                            );
                        }
                    }
                }
            }

            return null;
        }

        // CREATE - Opretter et produkt
        public void Add(Haarprodukter item)
        {
            using (SqlConnection connection = _databaseConnection.GetConnection())
            {
                connection.Open();

                string sql = @"INSERT INTO Haarprodukter
                               (ProduktID, ProduktNavn, Beskrivelse,
                                ProduktPris, LagerBeholdning, Billede)
                               VALUES
                               (@Id, @Navn, @Beskrivelse,
                                @Pris, @Lager, @Billede)";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Id", item.ProduktID);
                    command.Parameters.AddWithValue("@Navn", item.ProduktNavn);
                    command.Parameters.AddWithValue("@Beskrivelse", item.Beskrivelse);
                    command.Parameters.AddWithValue("@Pris", item.ProduktPris);
                    command.Parameters.AddWithValue("@Lager", item.LagerBeholdning);

                    command.Parameters.AddWithValue(
                        "@Billede",
                        (object?)item.Billede ?? DBNull.Value
                    );

                    command.ExecuteNonQuery();
                }
            }
        }

        // UPDATE - Opdaterer et produkt
        public bool Update(Haarprodukter item)
        {
            using (SqlConnection connection = _databaseConnection.GetConnection())
            {
                connection.Open();

                string sql = @"UPDATE Haarprodukter
                               SET ProduktNavn = @Navn,
                                   Beskrivelse = @Beskrivelse,
                                   ProduktPris = @Pris,
                                   LagerBeholdning = @Lager,
                                   Billede = @Billede
                               WHERE ProduktID = @Id";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Id", item.ProduktID);
                    command.Parameters.AddWithValue("@Navn", item.ProduktNavn);
                    command.Parameters.AddWithValue("@Beskrivelse", item.Beskrivelse);
                    command.Parameters.AddWithValue("@Pris", item.ProduktPris);
                    command.Parameters.AddWithValue("@Lager", item.LagerBeholdning);

                    command.Parameters.AddWithValue(
                        "@Billede",
                        (object?)item.Billede ?? DBNull.Value
                    );

                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        // DELETE - Sletter et produkt
        public bool Delete(int id)
        {
            using (SqlConnection connection = _databaseConnection.GetConnection())
            {
                connection.Open();

                string sql = "DELETE FROM Haarprodukter WHERE ProduktID = @Id";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);

                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        // Finder næste ledige ID
        public int NaesteId()
        {
            using (SqlConnection connection = _databaseConnection.GetConnection())
            {
                connection.Open();

                string sql = "SELECT ISNULL(MAX(ProduktID), 0) + 1 FROM Haarprodukter";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    return (int)command.ExecuteScalar()!;
                }
            }
        }
    }
}
