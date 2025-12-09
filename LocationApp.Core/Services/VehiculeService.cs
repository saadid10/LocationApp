using LocationApp.Core.Data;
using LocationApp.Core.Models;
using System.Data.SqlClient;

namespace LocationApp.Core.Services;

public class VehiculeService
{
    private Database _db = new Database();

    public void AjouterVehicule(Vehicule v)
    {
        var con = _db.GetConnection();
        con.Open();

        var cmd = new SqlCommand(
            "INSERT INTO Vehicules (Marque, Modele, Disponible, Photo, TarifJournalier) VALUES (@marque, @modele, @disp, @photo, @tarif)", con);

        cmd.Parameters.AddWithValue("@marque", v.Marque);
        cmd.Parameters.AddWithValue("@modele", v.Modele);
        cmd.Parameters.AddWithValue("@disp", v.Disponible);
        cmd.Parameters.AddWithValue("@photo", v.Photo ?? (object)DBNull.Value);
        cmd.Parameters.AddWithValue("@tarif", v.TarifJournalier);

        cmd.ExecuteNonQuery();
        con.Close();
    }



    public void ModifierVehicule(Vehicule v)
    {
        var con = _db.GetConnection();
        con.Open();
        var cmd = new SqlCommand(
            "UPDATE Vehicules SET Marque=@m, Modele=@md, Disponible=@d, Photo=@p, TarifJournalier=@t WHERE Id=@id", con);
        cmd.Parameters.AddWithValue("@m", v.Marque);
        cmd.Parameters.AddWithValue("@md", v.Modele);
        cmd.Parameters.AddWithValue("@d", v.Disponible);
        cmd.Parameters.AddWithValue("@p", v.Photo ?? (object)DBNull.Value);
        cmd.Parameters.AddWithValue("@t", v.TarifJournalier);
        cmd.Parameters.AddWithValue("@id", v.Id);
        cmd.ExecuteNonQuery();
        con.Close();
    }

    public void SupprimerVehicule(int id)
    {
        var con = _db.GetConnection();
        con.Open();
        var cmd = new SqlCommand("DELETE FROM Vehicules WHERE Id=@id", con);
        cmd.Parameters.AddWithValue("@id", id);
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
                Disponible = (bool)rd["Disponible"],
                Photo = rd["Photo"] != DBNull.Value ? rd["Photo"].ToString() : null,
                TarifJournalier = rd["TarifJournalier"] != DBNull.Value ? (decimal)rd["TarifJournalier"] : 0
            });
        }
        con.Close();
        return list;
    }
}
