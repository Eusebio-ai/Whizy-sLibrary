using System.Net;
using System.Net.Mail;

namespace Whizy_sLibrary.Services
{
public class EmailService
    {
        public void SendEmail(string to, string subject, string body)
        {
            var client = new SmtpClient("smtp.gmail.com", 587)
            {
                Credentials = new NetworkCredential("your@email.com", "app-password"),
                EnableSsl = true
            };

            var mail = new MailMessage("your@email.com", to, subject, body);
            client.Send(mail);
        }
    }
}