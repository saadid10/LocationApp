using System.Data.SqlClient;

namespace LocationApp.Core.Data
{
    public class Database
    {
        private string connectionString = "Server=.\\SQLEXPRESS;Database=LocationDB;Trusted_Connection=True;TrustServerCertificate=True;";
        
        private SqlConnection _con;

        public Database()
        {
        }

        public void Initialize()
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

                // MIGRATION: Ajout colonne Photo si pas existe
                string alterVehicules = @"
                IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Vehicules' AND COLUMN_NAME = 'Photo')
                BEGIN
                    ALTER TABLE Vehicules ADD Photo NVARCHAR(255);
                END";
                SqlCommand cmdAlter = new SqlCommand(alterVehicules, conn);
                cmdAlter.ExecuteNonQuery();

                // MIGRATION: Ajout colonne TarifJournalier si pas existe
                string alterVehiculesTarif = @"
                IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Vehicules' AND COLUMN_NAME = 'TarifJournalier')
                BEGIN
                    ALTER TABLE Vehicules ADD TarifJournalier DECIMAL(18,2) DEFAULT 0;
                END";
                SqlCommand cmdAlterTarif = new SqlCommand(alterVehiculesTarif, conn);
                cmdAlterTarif.ExecuteNonQuery();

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
                // MIGRATION: Ajout colonne NombreJours si pas existe
                string alterLocations = @"
                IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Locations' AND COLUMN_NAME = 'NombreJours')
                BEGIN
                    ALTER TABLE Locations ADD NombreJours INT DEFAULT 1;
                END";
                SqlCommand cmdAlterLoc = new SqlCommand(alterLocations, conn);
                cmdAlterLoc.ExecuteNonQuery();
            }
        }
    }
}
