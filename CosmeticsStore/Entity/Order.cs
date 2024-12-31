using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    public class Order
    {
        private int id;
        private UserEntity user;
        private DateTime orderDate;
        private OrderStatus status;
        private decimal totalAmount;
        private List<OrderItem> orderItems;
        private string address;

        public int Id => id;
        public UserEntity User => user;
        public DateTime OrderDate => orderDate;
        public OrderStatus Status { get; private set; }
        public decimal TotalAmount { get; private set; }
        public string Address => address;
        public List<OrderItem> OrderItems => orderItems;

        public Order(int id, UserEntity user, DateTime orderDate, decimal totalAmount, OrderStatus status, string address, List<OrderItem> orderItems)
        {
            this.id = id;
            this.user = user;
            this.orderDate = orderDate;
            this.totalAmount = totalAmount;
            this.status = status;
            this.address = address;
            this.orderItems = orderItems ?? new List<OrderItem>();
        }

        public void RecalculateTotalAmount()
        {
            this.totalAmount = 0m;
            foreach (var item in orderItems)
            {
                totalAmount += item.Quantity * item.Product.Price;
            }
        }

        public void AddOrderItem(OrderItem orderItem)
        {
            orderItems.Add(orderItem);
            RecalculateTotalAmount(); 
        }
        public void UpdateStatus(OrderStatus newStatus)
        {
            // Optionally, you can add logic to ensure that status changes only happen in valid scenarios
            Status = newStatus;
        }
        public void SetTotalAmount(decimal totalAmount)
        {
            TotalAmount = totalAmount;
        }
    }
}
