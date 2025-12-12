using LocationApp.Core.Data;
using LocationApp.Core.Models;
using System.Data.SqlClient;

namespace LocationApp.Core.Services;

public class LocationService
{
    private Database _db = new Database();

    public void AjouterLocation(Location loc)
    {
        using (var con = _db.GetConnection())
        {
            con.Open();

            var cmd = new SqlCommand(
                "INSERT INTO Locations (ClientId, VehiculeId, DateLocation, NombreJours) VALUES (@c, @v, @d, @nb)", con);

            cmd.Parameters.AddWithValue("@c", loc.ClientId);
            cmd.Parameters.AddWithValue("@v", loc.VehiculeId);
            cmd.Parameters.AddWithValue("@d", loc.DateLocation);
            cmd.Parameters.AddWithValue("@nb", loc.NombreJours);

            cmd.ExecuteNonQuery();

            // Marquer véhicule comme non disponible
            var cmd2 = new SqlCommand("UPDATE Vehicules SET Disponible=0 WHERE Id=@v", con);
            cmd2.Parameters.AddWithValue("@v", loc.VehiculeId);
            cmd2.ExecuteNonQuery();
        }
    }

    public List<LocationViewModel> ListerLocations()
    {
        var list = new List<LocationViewModel>();
        using (var con = _db.GetConnection())
        {
            con.Open();

            var query = @"
            SELECT L.Id, L.ClientId, C.Nom as NomClient, C.Email as ClientEmail, L.VehiculeId, V.Marque, V.Modele, L.DateLocation, L.NombreJours 
            FROM Locations L
            INNER JOIN Clients C ON L.ClientId = C.Id
            INNER JOIN Vehicules V ON L.VehiculeId = V.Id";

            var cmd = new SqlCommand(query, con);
            using (var rd = cmd.ExecuteReader())
            {
                while (rd.Read())
                {
                    list.Add(new LocationViewModel
                    {
                        Id = (int)rd["Id"],
                        ClientId = (int)rd["ClientId"],
                        NomClient = rd["NomClient"].ToString(),
                        ClientEmail = rd["ClientEmail"].ToString(),
                        VehiculeId = (int)rd["VehiculeId"],
                        NomVehicule = $"{rd["Marque"]} {rd["Modele"]}",
                        DateLocation = (DateTime)rd["DateLocation"],
                        NombreJours = rd["NombreJours"] != DBNull.Value ? (int)rd["NombreJours"] : 1
                    });
                }
            }
        }
        return list;
    }
}
