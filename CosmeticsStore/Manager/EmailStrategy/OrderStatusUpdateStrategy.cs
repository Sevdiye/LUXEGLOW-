using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Manager.EmailStrategy
{
    public class OrderStatusUpdateStrategy: IEmailStrategy
    {
        private readonly string smtpServer = "smtp.gmail.com";
        private readonly int smtpPort = 587;
        private readonly string senderEmail = "luxegloweindhoven@gmail.com";
        private readonly string senderPassword = "udae hwtt ezrm haqk";
        public void SendEmail(string to, string subject, string body)
        {
            SmtpClient smtpClient = new SmtpClient(smtpServer)
            {
                Port = smtpPort,
                Credentials = new NetworkCredential(senderEmail, senderPassword),
                EnableSsl = true
            };

            MailMessage mailMessage = new MailMessage
            {
                From = new MailAddress(senderEmail),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };

            mailMessage.To.Add(to);

            smtpClient.Send(mailMessage);
        }
    }
    

}

