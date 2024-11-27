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
                using (SmtpClient client = new SmtpClient(_smtpHost))
                {
                    client.Port = _smtpPort;
                    client.EnableSsl = true;
                    client.UseDefaultCredentials = false;
                    client.Credentials = new NetworkCredential(_senderEmail, _senderPassword);

                    // Create the email message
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
                                    </ul>
                                    <p>{sessionType}: {sessionDate} at {sessionTime}</p>
                                    <p>Best regards,</p>
                                    <p>LuxeGlow</p>
                                </body>
                            </html>"
                    };
                    message.To.Add(user.Email);

                    // Send the email
                    client.Send(message);
                }
            }
            catch (Exception ex)
            {
                // Just throw a new exception
                throw new Exception("An error occurred while sending the registration email.", ex);
            }
        }
    }
}
