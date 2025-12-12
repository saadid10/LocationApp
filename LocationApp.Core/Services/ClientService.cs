using LocationApp.Core.Data;
using LocationApp.Core.Models;
using System.Data.SqlClient;

namespace LocationApp.Core.Services;

public class ClientService
{
    private Database _db = new Database();

    public void AjouterClient(Client c)
    {
        using (var con = _db.GetConnection())
        {
            con.Open();
            var cmd = new SqlCommand(
                "INSERT INTO Clients (Nom, Email) VALUES (@nom, @email)", con);

            cmd.Parameters.AddWithValue("@nom", c.Nom);
            cmd.Parameters.AddWithValue("@email", c.Email);

            cmd.ExecuteNonQuery();
        }
    }



    public List<Client> ListerClients()
    {
        var list = new List<Client>();
        using (var con = _db.GetConnection())
        {
            con.Open();
            var cmd = new SqlCommand("SELECT * FROM Clients", con);
            using (var rd = cmd.ExecuteReader())
            {
                while (rd.Read())
                {
                    list.Add(new Client
                    {
                        Id = (int)rd["Id"],
                        Nom = rd["Nom"].ToString(),
                        Email = rd["Email"].ToString()
                    });
                }
            }
        }
        return list;
    }
}
