using System;
using System.Net;
using System.Net.Mail;
using Entity;

namespace Manager.EmailStrategy
{
    public class RegistrationEmailStrategy : IEmailStrategy
    {
        public void SendEmail(UserEntity user, object context)
        {
            if (context is not null)
            {
                throw new ArgumentException("Registration Email does not require additional context");
            }

            string subject = "Welcome to LuxeGlow!";
            string body = $@"
                <p>Dear {user.FirstName} {user.LastName},</p>
                <p>Thank you for registering at LuxeGlow.</p>
                <p>You can now log in and enjoy our services.</p>
                <p>Best regards,<br/> LuxeGlow Team</p>";

            EmailHelper.Send(user.Email, subject, body);
        }
    }
}
