using LocationApp.Core.Data;
using LocationApp.Core.Models;
using System.Data.SqlClient;

namespace LocationApp.Core.Services;

public class ClientService
{
    private Database _db = new Database();

    public void AjouterClient(Client c)
    {
        var con = _db.GetConnection();
        con.Open();

        var cmd = new SqlCommand(
            "INSERT INTO Clients (Nom, Email) VALUES (@nom, @email)", con);

        cmd.Parameters.AddWithValue("@nom", c.Nom);
        cmd.Parameters.AddWithValue("@email", c.Email);

        cmd.ExecuteNonQuery();
        con.Close();
    }



    public List<Client> ListerClients()
    {
        var list = new List<Client>();
        var con = _db.GetConnection();
        con.Open();

        var cmd = new SqlCommand("SELECT * FROM Clients", con);
        var rd = cmd.ExecuteReader();

        while (rd.Read())
        {
            list.Add(new Client
            {
                Id = (int)rd["Id"],
                Nom = rd["Nom"].ToString(),
                Email = rd["Email"].ToString()
            });
        }
        con.Close();
        return list;
    }
}
