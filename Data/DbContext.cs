using System;
using Microsoft.Data.SqlClient; // O Microsoft.Data.SqlClient según el paquete 

namespace TechApp.Data
{
    public class DbContext
    {
        private static DbContext _instance;
        private readonly string _connectionString = @"Server=DESKTOP-GV28GRG\SQLEXPRESS;Database=TechInventoryDb;Trusted_Connection=True;TrustServerCertificate=True";

        private DbContext() { }

        public static DbContext Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new DbContext();
                }
                return _instance;
            }
        }

        public SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}