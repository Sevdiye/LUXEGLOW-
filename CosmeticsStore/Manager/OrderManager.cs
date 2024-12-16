using System;
using System.Collections.Generic;
using Entity;
using DataAcceessLayer;

namespace Manager
{
    public class OrderManager
    {
        private readonly IOrderDAO _orderDAO;

        public OrderManager(IOrderDAO orderDAO)
        {
            _orderDAO = orderDAO;
        }

        public bool AddOrder(Order order)
        {
            if (order == null || order.User == null || order.OrderItems == null || order.OrderItems.Count == 0)
            {
                return false;
            }

            int result = _orderDAO.AddOrder(order);
            return result > 0;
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

        public bool AddOrderItem(OrderItem orderItem)
        {
            if (orderItem == null || orderItem.Order == null || orderItem.Product == null || orderItem.Quantity <= 0)
            {
                return false;
            }

            _orderDAO.AddOrderItem(orderItem);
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
