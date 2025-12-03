using LocationApp.Data;
using LocationApp.Models;
using System.Data.SqlClient;

namespace LocationApp.Services;

public class LocationService
{
    private Database _db = new Database();

    public void AjouterLocation(Location loc)
    {
        var con = _db.GetConnection();
        con.Open();

        var cmd = new SqlCommand(
            "INSERT INTO Locations (ClientId, VehiculeId, DateLocation) VALUES (@c, @v, @d)", con);

        cmd.Parameters.AddWithValue("@c", loc.ClientId);
        cmd.Parameters.AddWithValue("@v", loc.VehiculeId);
        cmd.Parameters.AddWithValue("@d", loc.DateLocation);

        cmd.ExecuteNonQuery();

        // Marquer véhicule comme non disponible
        var cmd2 = new SqlCommand("UPDATE Vehicules SET Disponible=0 WHERE Id=@v", con);
        cmd2.Parameters.AddWithValue("@v", loc.VehiculeId);
        cmd2.ExecuteNonQuery();

        con.Close();
    }
}
