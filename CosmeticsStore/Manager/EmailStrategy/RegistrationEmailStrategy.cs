using System;
using System.Net;
using System.Net.Mail;
using Entity;

namespace Manager.EmailStrategy
{
    public class RegistrationEmailStrategy : IEmailStrategy
    {
        private readonly string _smtpHost = "smtp.sendgrid.net";
        private readonly int _smtpPort = 587;
        private readonly string _senderEmail = "luxegloweindhoven@gmail.com"; 
        private readonly string _sendGridApiKey = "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";

        public void SendEmail(UserEntity user, string information)
        {
            try
            {
                using (SmtpClient client = new SmtpClient(_smtpHost))
                {
                    client.Port = _smtpPort;
                    client.EnableSsl = true;
                    client.UseDefaultCredentials = false;
                    client.Credentials = new NetworkCredential("apikey", _sendGridApiKey);

                    MailMessage message = new MailMessage
                    {
                        From = new MailAddress(_senderEmail),
                        Subject = "Registration Confirmation",
                        IsBodyHtml = true,
                        Body = $@"
                   
                            <h2>Hello {user.FirstName} {user.LastName},</h2>
                            <p>{information}</p>
                            <p>Your account has been successfully created. Here are your details:</p>
                            <ul>
                                <li>Email: {user.Email}</li>
                                <li>Phone: {user.PhoneNumber}</li>
                                <li>Address: {user.Address}</li>
                            </ul>
                            <p>Best regards,</p>
                            <p>LuxeGlow</p>"
                    };
                    message.To.Add(user.Email);

                    client.Send(message);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while sending the registration email.", ex);
            }
        }

    }
}

//sendGrid 
//Luxeglow.12345678
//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