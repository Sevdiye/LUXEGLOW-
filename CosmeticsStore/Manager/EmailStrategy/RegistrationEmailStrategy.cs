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
        private readonly string _senderEmail = "luxegloweindhoven@gmail.com"; // Update with your verified SendGrid sender
        private readonly string _sendGridApiKey = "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"; // Replace with your SendGrid API Key

        public void SendEmail(UserEntity user, string information)
        {
            try
            {
                string[] infoParts = information.Split(new string[] { "&&" }, StringSplitOptions.None);
                string sessionType = infoParts[0].Trim();
                string sessionDate = infoParts[1].Trim();
                string sessionTime = infoParts[2].Trim();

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
                            <html>
                                <body>
                                    <h2>Hello {user.FirstName} {user.LastName},</h2>
                                    <p>Thank you for registering at our platform.</p>
                                    <p>Your account has been successfully created. Here are your details:</p>
                                    <ul>
                                        <li>Email: {user.Email}</li>
                                        <li>Phone: {user.PhoneNumber}</li>
<li>Phone: {user.PhoneNumber}</li>
                                    </ul>
                                    <p>{sessionType}: {sessionDate} at {sessionTime}</p>
                                    <p>Best regards,</p>
                                    <p>LuxeGlow</p>
                                </body>
                            </html>"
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