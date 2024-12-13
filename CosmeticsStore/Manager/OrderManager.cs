using System;
using System.Collections.Generic;
using Entity;
using DataAcceessLayer;

namespace BusinessLayer
{
    public class OrderManager
    {
        private readonly IOrderDAO _orderDAO;

        public OrderManager(IOrderDAO orderDAO)
        {
            _orderDAO = orderDAO ?? throw new ArgumentNullException(nameof(orderDAO));
        }

        public bool AddOrder(Order order)
        {
            if (order == null)
            {
                return false;
            }

            _orderDAO.AddOrder(order);
            return true;
        }

        public List<Order> GetOrdersByUserId(int userId)
        {
            if (userId <= 0)
            {
                return new List<Order>();
            }

            return _orderDAO.GetOrdersByUserId(userId);
        }

        public Order GetCartByUserId(int userId)
        {
            if (userId <= 0)
            {
                return null;
            }

            return _orderDAO.GetCartByUserId(userId);
        }

        public bool AddOrderItem(int orderId, int productId, int quantity)
        {
            if (orderId <= 0 || productId <= 0 || quantity <= 0)
            {
                return false;
            }

            _orderDAO.AddOrderItem(orderId, productId, quantity);
            return true;
        }

        public List<OrderItem> GetOrderItemsByOrderId(int orderId)
        {
            if (orderId <= 0)
            {
                return new List<OrderItem>();
            }

            return _orderDAO.GetOrderItemsByOrderId(orderId);
        }
    }
}
