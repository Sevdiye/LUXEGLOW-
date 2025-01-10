using System.Net;
using System.Net.Mail;
using System;
using Entity;

namespace Manager.EmailStrategy
{
    public class OrderConfirmationStrategy : IEmailStrategy
    {
        public void SendEmail(UserEntity user, object context)
        {
            if (context is not Order order)
                throw new ArgumentException("Invalid context for Order Confirmation Email");

            string subject = "Order Confirmation";
            string body = $@"
               <p>Dear {user.FirstName},</p>
               <p>Your order has been successfully placed!</p>
               <p><strong>Total Amount:</strong> €{order.TotalAmount}</p>
               <p>You can find more information about your order in your profile and follow the status of your order.</p>
               <p>Thank you for shopping with us!</p>";

            EmailHelper.Send(user.Email, subject, body);
        }
    }
}
