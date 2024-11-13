using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entity;
using System;
using System.Net;
using System.Net.Mail;

namespace Manager.EmailStrategy
{
    public class RegistrationEmail : IEmailStrategy
    {
        private readonly string _smtpHost = "smtp.outlook.com"; 
        private readonly int _smtpPort = 587;
        private readonly string _senderEmail = "s.islyamova@student.fontys.nl";
        private readonly string _senderPassword = "Flifglouwog5";

        public void SendEmail(UserEntity user, string information)
        {
            try
            {
            
                using (var smtpClient = new SmtpClient(_smtpHost, _smtpPort))
                {
                    smtpClient.Credentials = new NetworkCredential(_senderEmail, _senderPassword);
                    smtpClient.EnableSsl = true; 

                    
                    var mailMessage = new MailMessage
                    {
                        From = new MailAddress(_senderEmail),
                        Subject = "Registration Confirmation",
                        Body = GenerateEmailBody(user, information),
                        IsBodyHtml = true
                    };

                    mailMessage.To.Add(user.Email); 

                   
                    smtpClient.Send(mailMessage);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending email: {ex.Message}");
            }
        }

        
        private string GenerateEmailBody(UserEntity user, string information)
        {
         
            return $@"
                <html>
                <body>
                    <h2>Hello {user.FirstName} {user.LastName},</h2>
                    <p>Thank you for registering at our platform.</p>
                    <p>Your account has been successfully created. Here are your details:</p>
                    <ul>
                        <li>Email: {user.Email}</li>
                        <li>Phone: {user.PhoneNumber}</li>
                    </ul>
                    <p>{information}</p>
                    <p>Best regards,</p>
                    <p>LuxeGlow</p>
                </body>
                </html>";
        }
    }

}

