using System.Collections.Generic;
using DataAcceessLayer;
using Entity;

namespace Manager
{
    public class OrderManager
    {
        private readonly IOrderDAO orderDAO;

        public OrderManager(IOrderDAO orderDAO)
        {
            this.orderDAO = orderDAO;
        }

        public void AddOrder(Order order)
        {
            this.orderDAO.AddOrder(order);
        }

        public List<Order> GetOrdersByUserId(int userId)
        {
            return this.orderDAO.GetOrdersByUserId(userId);
        }

        public void AddOrderItem(OrderItem orderItem)
        {
            this.orderDAO.AddOrderItem(orderItem);
        }
    }
}
