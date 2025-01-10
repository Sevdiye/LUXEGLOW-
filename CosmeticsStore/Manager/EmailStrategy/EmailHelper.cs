using System.Net;
using System.Net.Mail;

namespace Manager.EmailStrategy
{
    public static class EmailHelper
    {
        private static readonly string SmtpServer = "smtp.gmail.com";
        private static readonly int SmtpPort = 587;
        private static readonly string SenderEmail = "luxegloweindhoven@gmail.com";
        private static readonly string SenderPassword = "udae hwtt ezrm haqk";

        public static void Send(string to, string subject, string body)
        {
            using var smtpClient = new SmtpClient(SmtpServer)
            {
                Port = SmtpPort,
                Credentials = new NetworkCredential(SenderEmail, SenderPassword),
                EnableSsl = true
            };

            using var mailMessage = new MailMessage
            {
                From = new MailAddress(SenderEmail),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };

            mailMessage.To.Add(to);
            smtpClient.Send(mailMessage);
        }
    }
}
