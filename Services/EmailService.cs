using MailKit.Net.Smtp;
using MimeKit;

namespace LocationApp.Services;

public class EmailService
{
    public void EnvoyerEmail(string to, string sujet, string message)
    {
        var email = new MimeMessage();
        email.From.Add(new MailboxAddress("Location Voitures", "tonemail@gmail.com"));
        email.To.Add(MailboxAddress.Parse(to));
        email.Subject = sujet;
        email.Body = new TextPart("plain") { Text = message };

        using (var smtp = new SmtpClient())
        {
            smtp.Connect("smtp.gmail.com", 587, false);
            smtp.Authenticate("saaadid7051@gmail.com", "saadidid20042004/*-/*-");
            smtp.Send(email);
            smtp.Disconnect(true);
        }
    }
}
