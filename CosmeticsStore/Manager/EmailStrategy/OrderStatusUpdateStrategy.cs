using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Entity;

namespace Manager.EmailStrategy
{
    public class OrderStatusUpdateStrategy: IEmailStrategy
    {
        public void SendEmail(UserEntity user, object context)
        {
            if (context is not Order order)
                throw new ArgumentException("Invalid context for Order Confirmation Email");

            string subject = $"Order #{order.Id} Status Update";
            string body = $@"
                <p>Dear {user.FirstName},</p>
                <p>Your order status has been updated to <strong>{order.Status}</strong>.</p>
                <p>Order ID: {order.Id}</p>
                <p>Total Amount: €{order.TotalAmount}</p>
                <p>Thank you for shopping with us!</p>";

            EmailHelper.Send(user.Email, subject, body);
        }
    }
 }
    



