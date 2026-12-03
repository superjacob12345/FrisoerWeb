using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;

namespace KlasseLib
{
    public class DatabaseConnection
    {
        private readonly string _connectionString;

        public DatabaseConnection(string connectionString)
        {
            _connectionString = connectionString;
        }

        public SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}