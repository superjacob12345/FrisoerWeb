using KlasseLib;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace KlasseLib.Repositories
{
    public class UserRepository
    {
        private readonly DatabaseConnection _databaseConnection;

        public UserRepository(DatabaseConnection databaseConnection)
        {
            _databaseConnection = databaseConnection;
        }

        // Tester forbindelsen til SQL-databasen
        public void TestForbindelse()
        {
            using SqlConnection forbindelse =
                _databaseConnection.GetConnection();

            forbindelse.Open();
        }

        // Opretter et LoginUser-objekt ud fra en række i SQL
        private LoginUser LæsBruger(SqlDataReader reader)
        {
            return new LoginUser(
                Convert.ToInt32(reader["UserId"]),
                reader["PhoneNumber"].ToString()!.Trim(),
                reader["Name"].ToString()!.Trim(),
                reader["Email"].ToString()!.Trim(),
                reader["Password"].ToString()!,
                reader["Rolle"].ToString()!.Trim(),
                reader["Ekspertise"].ToString()!.Trim(),
                Convert.ToBoolean(reader["erFrisoer"]),
                Convert.ToBoolean(reader["erAdmin"])
            );
        }

        // Henter alle brugere
        public List<LoginUser> GetAll()
        {
            List<LoginUser> brugere = new List<LoginUser>();

            using SqlConnection forbindelse =
                _databaseConnection.GetConnection();

            forbindelse.Open();

            string sql = "SELECT * FROM LoginUser";

            using SqlCommand command = new SqlCommand(sql, forbindelse);
            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                brugere.Add(LæsBruger(reader));
            }

            return brugere;
        }

        // Finder en bruger ud fra ID
        public LoginUser? GetById(int id)
        {
            using SqlConnection forbindelse =
                _databaseConnection.GetConnection();

            forbindelse.Open();

            string sql = "SELECT * FROM LoginUser WHERE UserId = @UserId";

            using SqlCommand command = new SqlCommand(sql, forbindelse);
            command.Parameters.Add("@UserId", SqlDbType.Int).Value = id;

            using SqlDataReader reader = command.ExecuteReader();

            if (reader.Read())
            {
                return LæsBruger(reader);
            }

            return null;
        }

        // Kontrollerer om en e-mail allerede findes
        public bool EmailFindes(string email)
        {
            using SqlConnection forbindelse =
                _databaseConnection.GetConnection();

            forbindelse.Open();

            string sql = "SELECT COUNT(*) FROM LoginUser WHERE Email = @Email";

            using SqlCommand command = new SqlCommand(sql, forbindelse);
            command.Parameters.Add("@Email", SqlDbType.NVarChar, 50).Value =
                email.Trim();

            int antal = Convert.ToInt32(command.ExecuteScalar());

            return antal > 0;
        }

        // Finder en bruger ud fra e-mail
        public LoginUser? GetByEmail(string email)
        {
            using SqlConnection forbindelse =
                _databaseConnection.GetConnection();

            forbindelse.Open();

            string sql = "SELECT * FROM LoginUser WHERE Email = @Email";

            using SqlCommand command = new SqlCommand(sql, forbindelse);
            command.Parameters.Add("@Email", SqlDbType.NVarChar, 50).Value =
                email.Trim();

            using SqlDataReader reader = command.ExecuteReader();

            if (reader.Read())
            {
                return LæsBruger(reader);
            }

            return null;
        }

        public void OpretTestbrugere()
        {
            PasswordHasher<LoginUser> hasher =
                new PasswordHasher<LoginUser>();

            // Dorthe
            if (!EmailFindes("dorthe@frisoer.dk"))
            {
                LoginUser dorthe = new LoginUser(
                    1, "11111111", "Dorthe",
                    "dorthe@frisoer.dk", "",
                    "Frisoer", "Dameklip og farvning");

                dorthe.erFrisoer = true;
                dorthe.erAdmin = true;
                dorthe.password =
                    hasher.HashPassword(dorthe, "Frisoer123!");

                Add(dorthe);
            }

            // Mikkel
            if (!EmailFindes("mikkel@frisoer.dk"))
            {
                LoginUser mikkel = new LoginUser(
                    2, "22222222", "Mikkel",
                    "mikkel@frisoer.dk", "",
                    "Frisoer", "Herreklip og skæg");

                mikkel.erFrisoer = true;
                mikkel.password =
                    hasher.HashPassword(mikkel, "Frisoer123!");

                Add(mikkel);
            }

            // Maaz
            if (!EmailFindes("maaz@frisoer.dk"))
            {
                LoginUser maaz = new LoginUser(
                    3, "33333333", "Maaz",
                    "maaz@frisoer.dk", "",
                    "Frisoer", "Striber og hårkur");

                maaz.erFrisoer = true;
                maaz.password =
                    hasher.HashPassword(maaz, "Frisoer123!");

                Add(maaz);
            }

            // Karen
            if (!EmailFindes("kunde@test.dk"))
            {
                LoginUser karen = new LoginUser(
                    4, "44444444", "Karen Jensen",
                    "kunde@test.dk", "",
                    "Kunde", "");

                karen.password =
                    hasher.HashPassword(karen, "Kunde123!");

                Add(karen);
            }
        }


        // Henter alle brugere med en bestemt rolle
        public List<LoginUser> GetByRolle(string rolle)
        {
            List<LoginUser> brugere = new List<LoginUser>();

            using SqlConnection forbindelse =
                _databaseConnection.GetConnection();

            forbindelse.Open();

            string sql = "SELECT * FROM LoginUser WHERE Rolle = @Rolle";

            using SqlCommand command = new SqlCommand(sql, forbindelse);
            command.Parameters.Add("@Rolle", SqlDbType.NVarChar, 20).Value =
                rolle.Trim();

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                brugere.Add(LæsBruger(reader));
            }

            return brugere;
        }

        // Finder en frisør ud fra ID
        public LoginUser? GetFrisoer(int id)
        {
            LoginUser? user = GetById(id);

            if (user == null || !user.erFrisoer)
            {
                return null;
            }

            return user;
        }

        // Opdaterer en brugers rolle
        public void UpdateRolle(int id, string newRolle)
        {
            using SqlConnection forbindelse =
                _databaseConnection.GetConnection();

            forbindelse.Open();

            string sql =
                "UPDATE LoginUser SET Rolle = @Rolle WHERE UserId = @UserId";

            using SqlCommand command = new SqlCommand(sql, forbindelse);

            command.Parameters.Add("@Rolle", SqlDbType.NVarChar, 20).Value =
                newRolle;

            command.Parameters.Add("@UserId", SqlDbType.Int).Value = id;

            command.ExecuteNonQuery();
        }

        // Finder det næste ledige ID
        public int NaesteId()
        {
            using SqlConnection forbindelse =
                _databaseConnection.GetConnection();

            forbindelse.Open();

            string sql =
                "SELECT ISNULL(MAX(UserId), 0) + 1 FROM LoginUser";

            using SqlCommand command = new SqlCommand(sql, forbindelse);

            return Convert.ToInt32(command.ExecuteScalar());
        }

        // Tilføjer en ny bruger
        public void Add(LoginUser item)
        {
            if (GetById(item.userId) != null)
            {
                throw new ArgumentException(
                    $"Der findes allerede en bruger med ID {item.userId}");
            }

            using SqlConnection forbindelse =
                _databaseConnection.GetConnection();

            forbindelse.Open();

            string sql = @"
                INSERT INTO LoginUser
                (UserId, PhoneNumber, Name, Email, Password,
                 Rolle, Ekspertise, erFrisoer, erAdmin)
                VALUES
                (@UserId, @PhoneNumber, @Name, @Email, @Password,
                 @Rolle, @Ekspertise, @erFrisoer, @erAdmin)";

            using SqlCommand command = new SqlCommand(sql, forbindelse);

            command.Parameters.Add("@UserId", SqlDbType.Int).Value =
                item.userId;

            command.Parameters.Add("@PhoneNumber", SqlDbType.NChar, 10).Value =
                item.phoneNumber;

            command.Parameters.Add("@Name", SqlDbType.NVarChar, 50).Value =
                item.name;

            command.Parameters.Add("@Email", SqlDbType.NVarChar, 50).Value =
                item.email;

            command.Parameters.Add("@Password", SqlDbType.NVarChar, -1).Value =
                item.password;

            command.Parameters.Add("@Rolle", SqlDbType.NVarChar, 20).Value =
                item.rolle;

            command.Parameters.Add("@Ekspertise", SqlDbType.NVarChar, 100).Value =
                item.ekspertise;

            command.Parameters.Add("@erFrisoer", SqlDbType.Bit).Value =
                item.erFrisoer;

            command.Parameters.Add("@erAdmin", SqlDbType.Bit).Value =
                item.erAdmin;

            command.ExecuteNonQuery();
        }

        // Opdaterer en eksisterende bruger
        public bool Update(LoginUser item)
        {
            using SqlConnection forbindelse =
                _databaseConnection.GetConnection();

            forbindelse.Open();

            string sql = @"
                UPDATE LoginUser
                SET PhoneNumber = @PhoneNumber,
                    Name = @Name,
                    Email = @Email,
                    Password = @Password,
                    Rolle = @Rolle,
                    Ekspertise = @Ekspertise,
                    erFrisoer = @erFrisoer,
                    erAdmin = @erAdmin
                WHERE UserId = @UserId";

            using SqlCommand command = new SqlCommand(sql, forbindelse);

            command.Parameters.Add("@UserId", SqlDbType.Int).Value =
                item.userId;

            command.Parameters.Add("@PhoneNumber", SqlDbType.NChar, 10).Value =
                item.phoneNumber;

            command.Parameters.Add("@Name", SqlDbType.NVarChar, 50).Value =
                item.name;

            command.Parameters.Add("@Email", SqlDbType.NVarChar, 50).Value =
                item.email;

            command.Parameters.Add("@Password", SqlDbType.NVarChar, -1).Value =
                item.password;

            command.Parameters.Add("@Rolle", SqlDbType.NVarChar, 20).Value =
                item.rolle;

            command.Parameters.Add("@Ekspertise", SqlDbType.NVarChar, 100).Value =
                item.ekspertise;

            command.Parameters.Add("@erFrisoer", SqlDbType.Bit).Value =
                item.erFrisoer;

            command.Parameters.Add("@erAdmin", SqlDbType.Bit).Value =
                item.erAdmin;

            return command.ExecuteNonQuery() > 0;
        }

        // Opdaterer en brugers adgangskode
        public bool UpdatePassword(int id, string newPassword)
        {
            using SqlConnection forbindelse =
                _databaseConnection.GetConnection();

            forbindelse.Open();

            string sql =
                "UPDATE LoginUser SET Password = @Password WHERE UserId = @UserId";

            using SqlCommand command = new SqlCommand(sql, forbindelse);

            command.Parameters.Add("@Password", SqlDbType.NVarChar, -1).Value =
                newPassword;

            command.Parameters.Add("@UserId", SqlDbType.Int).Value = id;

            return command.ExecuteNonQuery() > 0;
        }

        // Sletter en bruger
        public bool Delete(int id)
        {
            using SqlConnection forbindelse =
                _databaseConnection.GetConnection();

            forbindelse.Open();

            string sql = "DELETE FROM LoginUser WHERE UserId = @UserId";

            using SqlCommand command = new SqlCommand(sql, forbindelse);

            command.Parameters.Add("@UserId", SqlDbType.Int).Value = id;

            return command.ExecuteNonQuery() > 0;
        }
    }
}

