namespace LocationApp.Core.Models;

public class Location
{
    public int Id { get; set; }
    public int ClientId { get; set; }
    public int VehiculeId { get; set; }
    public DateTime DateLocation { get; set; }
    public int NombreJours { get; set; }
}
