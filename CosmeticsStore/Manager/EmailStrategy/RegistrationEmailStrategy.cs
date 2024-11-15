using System;
using System.Net;
using System.Net.Mail;
using Entity;

namespace Manager.EmailStrategy
{
    public class RegistrationEmailStrategy : IEmailStrategy
    {
        private readonly string _smtpHost = "smtp.gmail.com";
        private readonly int _smtpPort = 587;
        private readonly string _senderEmail = "luxegloweindhoven@gmail.com";
        private readonly string _senderPassword = "luxeglow12345";

        public void SendEmail(UserEntity user, string information)
        {
            try
            {
                // Parse information (session type, date, and time)
                string[] infoParts = information.Split(new string[] { "&&" }, StringSplitOptions.None);
                string sessionType = infoParts[0].Trim();
                string sessionDate = infoParts[1].Trim();
                string sessionTime = infoParts[2].Trim();

                // Initialize SMTP client
                SmtpClient client = new SmtpClient(_smtpHost)
                {
                    Port = _smtpPort,
                    EnableSsl = true,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(_senderEmail, _senderPassword)
                };

                
                MailMessage message = new MailMessage
                {
                    From = new MailAddress(_senderEmail),
                    Subject = "Registration Confirmation",
                    IsBodyHtml = true,
                };
                message.To.Add(user.Email);

               
                string htmlBody = $@"
                <html>
                    <body>
                        <h2>Hello {user.FirstName} {user.LastName},</h2>
                        <p>Thank you for registering at our platform.</p>
                        <p>Your account has been successfully created. Here are your details:</p>
                        <ul>
                            <li>Email: {user.Email}</li>
                            <li>Phone: {user.PhoneNumber}</li>
                        </ul>
                        <p>{sessionType}: {sessionDate} at {sessionTime}</p>
                        <p>Best regards,</p>
                        <p>LuxeGlow</p>
                    </body>
                </html>";

                message.Body = htmlBody;

                
                client.Send(message);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending email: {ex.Message}");
            }
        }
    }
}
