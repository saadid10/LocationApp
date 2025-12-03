using LocationApp.Data;
using LocationApp.Models;
using System.Data.SqlClient;

namespace LocationApp.Services;

public class VehiculeService
{
    private Database _db = new Database();

    public void AjouterVehicule(Vehicule v)
    {
        var con = _db.GetConnection();
        con.Open();

        var cmd = new SqlCommand(
            "INSERT INTO Vehicules (Marque, Modele, Disponible) VALUES (@marque, @modele, @disp)", con);

        cmd.Parameters.AddWithValue("@marque", v.Marque);
        cmd.Parameters.AddWithValue("@modele", v.Modele);
        cmd.Parameters.AddWithValue("@disp", v.Disponible);

        cmd.ExecuteNonQuery();
        con.Close();
    }

    public List<Vehicule> ListerVehicules()
    {
        var list = new List<Vehicule>();
        var con = _db.GetConnection();
        con.Open();

        var cmd = new SqlCommand("SELECT * FROM Vehicules", con);
        var rd = cmd.ExecuteReader();

        while (rd.Read())
        {
            list.Add(new Vehicule
            {
                Id = (int)rd["Id"],
                Marque = rd["Marque"].ToString(),
                Modele = rd["Modele"].ToString(),
                Disponible = (bool)rd["Disponible"]
            });
        }
        con.Close();
        return list;
    }
}
