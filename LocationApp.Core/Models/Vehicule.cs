namespace LocationApp.Core.Models;

public class Vehicule
{
    public int Id { get; set; }
    public string Marque { get; set; }
    public string Modele { get; set; }
    public bool Disponible { get; set; }
    public string? Photo { get; set; }
    public decimal TarifJournalier { get; set; }
}
