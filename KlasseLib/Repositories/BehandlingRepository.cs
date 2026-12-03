using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using KlasseLib;

namespace KlasseLib.Repositories
{
    public class BehandlingRepository
    {
        private readonly DatabaseConnection _databaseConnection;

        public BehandlingRepository(DatabaseConnection databaseConnection)
        {
            _databaseConnection = databaseConnection;
        }

        // Henter alle behandlinger fra SQL
        public List<Behandling> GetAll()
        {
            List<Behandling> behandlinger = new List<Behandling>();

            using (SqlConnection connection = _databaseConnection.GetConnection())
            {
                connection.Open();

                string sql = "SELECT * FROM Behandling";

                using (SqlCommand command = new SqlCommand(sql, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        behandlinger.Add(new Behandling(
                            reader.GetInt32(0),
                            reader.GetString(1),
                            reader.GetDecimal(2),
                            reader.GetInt32(3)
                        ));
                    }
                }
            }

            return behandlinger;
        }

        // Finder en behandling ud fra dens ID
        public Behandling? GetById(int id)
        {
            using (SqlConnection connection = _databaseConnection.GetConnection())
            {
                connection.Open();

                string sql = "SELECT * FROM Behandling WHERE BehandlingId = @Id";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Behandling(
                                reader.GetInt32(0),
                                reader.GetString(1),
                                reader.GetDecimal(2),
                                reader.GetInt32(3)
                            );
                        }
                    }
                }
            }

            return null;
        }

        // Finder næste ledige ID
        public int NaesteId()
        {
            using (SqlConnection connection = _databaseConnection.GetConnection())
            {
                connection.Open();

                string sql = "SELECT ISNULL(MAX(BehandlingId), 0) + 1 FROM Behandling";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    return (int)command.ExecuteScalar()!;
                }
            }
        }

        // Opretter en ny behandling
        public void Add(Behandling item)
        {
            using (SqlConnection connection = _databaseConnection.GetConnection())
            {
                connection.Open();

                string sql = @"INSERT INTO Behandling
                    (BehandlingId, Navn, Pris, Varighed)
                    VALUES (@Id, @Navn, @Pris, @Varighed)";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Id", item.BehandlingId);
                    command.Parameters.AddWithValue("@Navn", item.Navn);
                    command.Parameters.AddWithValue("@Pris", item.Pris);
                    command.Parameters.AddWithValue("@Varighed", item.Varighed);

                    command.ExecuteNonQuery();
                }
            }
        }

        // Opdaterer en eksisterende behandling
        public bool Update(Behandling item)
        {
            using (SqlConnection connection = _databaseConnection.GetConnection())
            {
                connection.Open();

                string sql = @"UPDATE Behandling
                    SET Navn = @Navn,
                        Pris = @Pris,
                        Varighed = @Varighed
                    WHERE BehandlingId = @Id";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Id", item.BehandlingId);
                    command.Parameters.AddWithValue("@Navn", item.Navn);
                    command.Parameters.AddWithValue("@Pris", item.Pris);
                    command.Parameters.AddWithValue("@Varighed", item.Varighed);

                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        // Sletter en behandling
        public bool Delete(int id)
        {
            using (SqlConnection connection = _databaseConnection.GetConnection())
            {
                connection.Open();

                string sql = "DELETE FROM Behandling WHERE BehandlingId = @Id";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);

                    return command.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}
