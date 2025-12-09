using LocationApp.Models;
using LocationApp.Services;
using System;
using System.IO;
using QRCoder;
using iTextSharp.text;
using iTextSharp.text.pdf;

var clientService = new ClientService();
var vehiculeService = new VehiculeService();
var locationService = new LocationService();
var exportService = new ExportService();
var emailService = new EmailService();

// Fonction de validation email
bool ValiderEmail(string email)
{
    if (string.IsNullOrEmpty(email)) return false;
    if (!email.Contains("@") || !email.EndsWith(".com")) return false;

    var parties = email.Split('@');
    if (parties.Length != 2 || string.IsNullOrEmpty(parties[0]) || string.IsNullOrEmpty(parties[1].Replace(".com",""))) return false;

    return true;
}

// Fonction de génération PDF avec QR Code redimensionné et fichier unique
void GenererBonLocation(int idClient, int idVehicule)
{
    string nomFichier = $"bon_location_client{idClient}_vehicule{idVehicule}_{DateTime.Now.Ticks}.pdf";

    Document doc = new Document(PageSize.A4);
    PdfWriter.GetInstance(doc, new FileStream(nomFichier, FileMode.Create));
    doc.Open();
    doc.Add(new Paragraph($"Bon de location\nClient : {idClient}\nVéhicule : {idVehicule}\nDate : {DateTime.Now}"));

    // QR Code
    QRCodeGenerator qr = new QRCodeGenerator();
    var qrData = qr.CreateQrCode($"Client:{idClient}-Vehicule:{idVehicule}-Date:{DateTime.Now}", QRCodeGenerator.ECCLevel.Q);
    var code = new QRCode(qrData);

    using (var bmp = code.GetGraphic(20))
    using (var ms = new MemoryStream())
    {
        bmp.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
        iTextSharp.text.Image img = iTextSharp.text.Image.GetInstance(ms.ToArray());
        img.ScaleAbsolute(150f, 150f);
        img.Alignment = Element.ALIGN_CENTER;
        doc.Add(img);
    }

    doc.Close();
    Console.WriteLine($"PDF généré : {nomFichier}");
}


while (true)
{
    Console.WriteLine("=== MENU PRINCIPAL ===");
    Console.WriteLine("1. Back-office (Admin)");
    Console.WriteLine("2. Front-office (Client)");
    Console.WriteLine("3. Quitter");
    Console.Write("Choix : ");
    var mainChoix = Console.ReadLine();

    if (mainChoix == "1")
    {
        Console.WriteLine("=== BACK-OFFICE ===");
        Console.WriteLine("1. Ajouter Client");
        Console.WriteLine("2. Lister Clients");
        Console.WriteLine("3. Ajouter Véhicule");
        Console.WriteLine("4. Lister Véhicules");
        Console.WriteLine("5. Faire Location");
        Console.WriteLine("6. Export CSV Véhicules");
        Console.WriteLine("7. Générer PDF Bon Location");
        Console.WriteLine("8. Envoyer Email");
        Console.Write("Choix : ");
        var choix = Console.ReadLine();

        if (choix == "1")
        {
            Console.Write("Nom : "); string nom = Console.ReadLine();

            string email;
            do
            {
                Console.Write("Email : ");
                email = Console.ReadLine();
                if (!ValiderEmail(email))
                    Console.WriteLine("Email invalide ! Format attendu : *****@*****.com");
            } while (!ValiderEmail(email));

            clientService.AjouterClient(new Client { Nom = nom, Email = email });
            Console.WriteLine("Client ajouté !");
        }
        else if (choix == "2")
        {
            var clients = clientService.ListerClients();
            foreach (var c in clients) Console.WriteLine($"{c.Id} | {c.Nom} | {c.Email}");
        }
        else if (choix == "3")
        {
            Console.Write("Marque : "); string marque = Console.ReadLine();
            Console.Write("Modèle : "); string modele = Console.ReadLine();
            vehiculeService.AjouterVehicule(new Vehicule { Marque = marque, Modele = modele, Disponible = true });
            Console.WriteLine("Véhicule ajouté !");
        }
        else if (choix == "4")
        {
            var vehicules = vehiculeService.ListerVehicules();
            foreach (var v in vehicules) Console.WriteLine($"{v.Id} | {v.Marque} | {v.Modele} | Disponible: {v.Disponible}");
        }
        else if (choix == "5")
        {
            Console.Write("Id Client : "); int cid = int.Parse(Console.ReadLine());
            Console.Write("Id Véhicule : "); int vid = int.Parse(Console.ReadLine());
            locationService.AjouterLocation(new Location { ClientId = cid, VehiculeId = vid, DateLocation = DateTime.Now });
            Console.WriteLine("Location ajoutée !");
        }
        else if (choix == "6")
        {
            exportService.ExportVehiculesCSV(vehiculeService.ListerVehicules(), "vehicules.csv");
            Console.WriteLine("Export CSV terminé !");
        }
        else if (choix == "7")
        {
            Console.Write("Id Client : "); int cid = int.Parse(Console.ReadLine());
            Console.Write("Id Véhicule : "); int vid = int.Parse(Console.ReadLine());
            GenererBonLocation(cid, vid);
        }
        else if (choix == "8")
        {
            string to;
            do
            {
                Console.Write("Email destinataire : ");
                to = Console.ReadLine();
                if (!ValiderEmail(to))
                    Console.WriteLine("Email invalide ! Format attendu : *****@*****.com");
            } while (!ValiderEmail(to));

            Console.Write("Sujet : "); string sujet = Console.ReadLine();
            Console.Write("Message : "); string msg = Console.ReadLine();
            emailService.EnvoyerEmail(to, sujet, msg);
            Console.WriteLine("Email envoyé !");
        }
    }
    else if (mainChoix == "2")
    {
        Console.WriteLine("=== FRONT-OFFICE ===");
        Console.WriteLine("1. Créer compte");
        Console.WriteLine("2. Demander Location");
        Console.Write("Choix : ");
        var fChoix = Console.ReadLine();

        if (fChoix == "1")
        {
            Console.Write("Nom : "); string nom = Console.ReadLine();

            string email;
            do
            {
                Console.Write("Email : ");
                email = Console.ReadLine();
                if (!ValiderEmail(email))
                    Console.WriteLine("Email invalide ! Format attendu : *****@*****.com");
            } while (!ValiderEmail(email));

            clientService.AjouterClient(new Client { Nom = nom, Email = email });
            Console.WriteLine("Compte client créé !");
        }
        else if (fChoix == "2")
        {
            Console.Write("Votre Id Client : "); int cid = int.Parse(Console.ReadLine());
            Console.Write("Id Véhicule : "); int vid = int.Parse(Console.ReadLine());

            locationService.AjouterLocation(new Location { ClientId = cid, VehiculeId = vid, DateLocation = DateTime.Now });
            GenererBonLocation(cid, vid);

            var emailClient = clientService.ListerClients().Find(c => c.Id == cid).Email;
            emailService.EnvoyerEmail(emailClient, "Confirmation Location", "Votre location a été enregistrée !");
            Console.WriteLine("Location enregistrée et confirmation envoyée !");
        }
    }
    else if (mainChoix == "3") break;
}
