using System.Data.SqlClient;

namespace LocationApp.Data
{
    public class Database
    {
        private string connectionString = 
            "Server=.\\SQLEXPRESS;Database=LocationDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public Database()
        {
            CreateDatabaseIfNotExists();
            CreateTablesIfNotExists();
        }

        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        private void CreateDatabaseIfNotExists()
        {
            string masterConnection = 
                "Server=.\\SQLEXPRESS;Database=master;Trusted_Connection=True;TrustServerCertificate=True;";

            using (SqlConnection conn = new SqlConnection(masterConnection))
            {
                conn.Open();

                string query = "IF DB_ID('LocationDB') IS NULL CREATE DATABASE LocationDB;";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.ExecuteNonQuery();
            }
        }

        private void CreateTablesIfNotExists()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Table Clients
                string clientsTable = @"
                IF OBJECT_ID('Clients') IS NULL 
                CREATE TABLE Clients(
                    Id INT IDENTITY PRIMARY KEY,
                    Nom NVARCHAR(100),
                    Email NVARCHAR(100)
                );";

                SqlCommand cmdClients = new SqlCommand(clientsTable, conn);
                cmdClients.ExecuteNonQuery();

                // Table Vehicules
                string vehiculesTable = @"
                IF OBJECT_ID('Vehicules') IS NULL 
                CREATE TABLE Vehicules(
                    Id INT IDENTITY PRIMARY KEY,
                    Marque NVARCHAR(100),
                    Modele NVARCHAR(100),
                    Disponible BIT
                );";

                SqlCommand cmdVehicules = new SqlCommand(vehiculesTable, conn);
                cmdVehicules.ExecuteNonQuery();

                // Table Locations
                string locationsTable = @"
                IF OBJECT_ID('Locations') IS NULL 
                CREATE TABLE Locations(
                    Id INT IDENTITY PRIMARY KEY,
                    ClientId INT FOREIGN KEY REFERENCES Clients(Id),
                    VehiculeId INT FOREIGN KEY REFERENCES Vehicules(Id),
                    DateLocation DATETIME
                );";

                SqlCommand cmdLocations = new SqlCommand(locationsTable, conn);
                cmdLocations.ExecuteNonQuery();
            }
        }
    }
}
