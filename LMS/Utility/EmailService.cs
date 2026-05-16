using System.Net;
using System.Net.Mail;

namespace LMS.Utility
{
    public class EmailService
    {
        readonly IConfiguration _configuration;
        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public void SendEmail(string ToEmail,string subject,string body)
        {
            string fromEmail= _configuration.GetSection("Constants:fromEmail").Value;
            string fromEmailPassword= _configuration.GetSection("Constants:fromEmailPass").Value;
            MailMessage message = new MailMessage()
            {
                From=new MailAddress(fromEmail),
                Subject=subject, 
                Body=body,
                IsBodyHtml=true
            };

            message.To.Add(ToEmail);
            SmtpClient smtpClient = new SmtpClient("smtp.gmail.com")
            {
                Port = 587,
                Credentials = new NetworkCredential(fromEmail, fromEmailPassword),
                EnableSsl = true,
            };

            smtpClient.Send(message);
        }
    }
}
