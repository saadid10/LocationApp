namespace LocationApp.Core.Models;

public class LocationViewModel
{
    public int Id { get; set; }
    public int ClientId { get; set; }
    public string NomClient { get; set; }
    public string ClientEmail { get; set; }
    public int VehiculeId { get; set; }
    public string NomVehicule { get; set; }
    public DateTime DateLocation { get; set; }
    public int NombreJours { get; set; }
}
