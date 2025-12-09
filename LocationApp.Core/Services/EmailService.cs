using MailKit.Net.Smtp;
using MimeKit;

namespace LocationApp.Core.Services;

public class EmailService
{
    public void EnvoyerEmail(string to, string sujet, string message)
    {
        var email = new MimeMessage();
        email.From.Add(new MailboxAddress("Location Voitures", "tonemail@gmail.com"));
        email.To.Add(MailboxAddress.Parse(to));
        email.Subject = sujet;
        email.Body = new TextPart("plain") { Text = message };

        try
        {
            // Simulation par défaut pour éviter les erreurs de credentials en local
            // Si vous avez un mot de passe d'application valide, décommentez le code SMTP ci-dessus
            
            using (var smtp = new SmtpClient())
            {
                smtp.Connect("smtp.gmail.com", 587, false);
                smtp.Authenticate("saaadid7051@gmail.com", "ciaf epgo pvua ppnx");
                smtp.Send(email);
                smtp.Disconnect(true);
                
                // Log succès
                System.IO.File.AppendAllText("emails_log.txt", $"Date: {DateTime.Now}\nSuccess To: {to}\n-----------------\n");
            }
        }
        catch (Exception ex)
        {
            // En mode simulation, on ne lance pas d'exception si le SMTP échoue, on log juste
             System.IO.File.AppendAllText("emails_error_log.txt", ex.Message);
        }
    }
}
