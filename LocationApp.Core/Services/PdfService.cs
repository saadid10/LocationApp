using QRCoder;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;

namespace LocationApp.Core.Services;

public class PdfService
{
    public void GenererBonLocation(string nomClient, string nomVehicule, DateTime dateDebut, int nbJours)
    {
        string fileName = $"bon_location_{nomClient}_{DateTime.Now:yyyyMMddHHmmss}.pdf";
        Document doc = new Document(PageSize.A4); // Taille standard A4
        PdfWriter.GetInstance(doc, new FileStream(fileName, FileMode.Create));
        doc.Open();

        // Ajout du texte
        doc.Add(new Paragraph("BON DE LOCATION"));
        doc.Add(new Paragraph("------------------------------------------------"));
        doc.Add(new Paragraph($"Client : {nomClient}"));
        doc.Add(new Paragraph($"Véhicule : {nomVehicule}"));
        doc.Add(new Paragraph($"Date de début : {dateDebut:dd/MM/yyyy}"));
        doc.Add(new Paragraph($"Durée : {nbJours} jours"));
        doc.Add(new Paragraph("------------------------------------------------"));

        // Génération du QR Code
        QRCodeGenerator qr = new QRCodeGenerator();
        var qrData = qr.CreateQrCode($"Client:{nomClient}-Vehicule:{nomVehicule}-Date:{dateDebut:dd/MM/yyyy}", QRCodeGenerator.ECCLevel.Q);
        var code = new QRCode(qrData);

        using (var bmp = code.GetGraphic(20)) // 20 = taille des pixels du QR
        {
            // Convertir en image iTextSharp
            using (var ms = new MemoryStream())
            {
                bmp.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                iTextSharp.text.Image img = iTextSharp.text.Image.GetInstance(ms.ToArray());

                // REDIMENSIONNEMENT pour que le QR Code ne soit pas énorme
                img.ScaleAbsolute(150f, 150f); // 150x150 pixels
                img.Alignment = Element.ALIGN_CENTER;

                doc.Add(img);
            }
        }

        doc.Close();
    }
}
