using LocationApp.Core.Models;
using System.IO;

namespace LocationApp.Core.Services;

public class ExportService
{
    public void ExportVehiculesCSV(List<Vehicule> vehicules, string filePath)
    {
        using (var sw = new StreamWriter(filePath))
        {
            sw.WriteLine("Id,Marque,Modele,Disponible");
            foreach (var v in vehicules)
            {
                sw.WriteLine($"{v.Id},{v.Marque},{v.Modele},{v.Disponible}");
            }
        }
    }
}
