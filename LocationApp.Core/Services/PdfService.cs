using QRCoder;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;

namespace LocationApp.Core.Services;

public class PdfService
{
    public void GenererBonLocation(int idClient, int idVehicule)
    {
        Document doc = new Document(PageSize.A4); // Taille standard A4
        PdfWriter.GetInstance(doc, new FileStream("bon_location.pdf", FileMode.Create));
        doc.Open();

        // Ajout du texte
        doc.Add(new Paragraph($"Bon de location\nClient : {idClient}\nVéhicule : {idVehicule}"));

        // Génération du QR Code
        QRCodeGenerator qr = new QRCodeGenerator();
        var qrData = qr.CreateQrCode($"Client:{idClient}-Vehicule:{idVehicule}", QRCodeGenerator.ECCLevel.Q);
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
