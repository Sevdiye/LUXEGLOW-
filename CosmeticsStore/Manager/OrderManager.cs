using System;
using System.Collections.Generic;
using DataAcceessLayer;
using Entity;

namespace Manager
{
    public class OrderManager
    {
        private readonly IOrderDAO _orderDAO;

        public OrderManager(IOrderDAO orderDAO)
        {
            _orderDAO = orderDAO;
        }

        public void AddItemToCart(int userId, int productId, int quantity)
        {
            try
            {
                _orderDAO.AddItemToCart(userId, productId, quantity);
            }
            catch (Exception ex)
            {
                throw new Exception("Error while adding an item to the cart.", ex);
            }
        }
        public Order GetCartByUserId(int userId)
        {
            try
            {
                return _orderDAO.GetCartByUserId(userId);
            }
            catch (Exception ex)
            {
                throw new Exception("Error while retrieving the cart.", ex);
            }
        }
        public List<Order> GetOrdersByUserId(int userId)
        {
            try
            {
                return _orderDAO.GetOrdersByUserId(userId);
            }
            catch (Exception ex)
            {
                throw new Exception("Error while retrieving orders by user.", ex);
            }
        }
        public List<Order> GetAllOrders()
        {
            try
            {
                return _orderDAO.GetAllOrders();
            }
            catch (Exception ex)
            {
                throw new Exception("Error while retrieving all orders.", ex);
            }
        }
        public Order GetOrderById(int orderId)
        {
            try
            {
                return _orderDAO.GetOrderById(orderId);
            }
            catch (Exception ex)
            {
                throw new Exception("Error while retrieving the order by ID.", ex);
            }
        }
        public List<OrderItem> GetOrderItemsByOrderId(int orderId)
        {
            try
            {
                return _orderDAO.GetOrderItemsByOrderId(orderId);
            }
            catch (Exception ex)
            {
                throw new Exception("Error while retrieving order items by order ID.", ex);
            }
        }
        public void UpdateOrderTotalAmount(Order order)
        {
            try
            {
                _orderDAO.UpdateOrderTotalAmount(order.Id);
            }
            catch (Exception ex)
            {
                throw new Exception("Error while updating the order total amount.", ex);
            }
        }
        public void UpdateOrderTotalAmount(int orderId)
        {
            try
            {
                _orderDAO.UpdateOrderTotalAmount(orderId);
            }
            catch (Exception ex)
            {
                throw new Exception("Error while updating the order total amount by order ID.", ex);
            }
        }
        public void CancelOrder(int orderId)
        {
            try
            {
                _orderDAO.CancelOrder(orderId); 
            }
            catch (Exception ex)
            {
                throw new Exception("Error while canceling the order.", ex);
            }
        }
        public Dictionary<string, int> GetProductCategoryPurchaseCount()
        {
            try
            {
                return _orderDAO.GetProductCategoryPurchaseCount();
            }
            catch (Exception ex)
            {
                throw new Exception("Error while retrieving product category purchase count.", ex);
            }
        }
        public void RemoveOrderItem(int orderId, int productId)
        {
            try
            {
                _orderDAO.RemoveOrderItem(orderId, productId);
            }
            catch (Exception ex)
            {
                throw new Exception("Error while removing the order item.", ex);
            }
        }

        public void UpdateOrderItemQuantity(int orderId, int productId, int newQuantity)
        {
            try
            {
                _orderDAO.UpdateOrderItemQuantity(orderId, productId, newQuantity);
            }
            catch (Exception ex)
            {
                throw new Exception("Error while updating the order item quantity.", ex);
            }
        }
        public void UpdateOrderAddress(int orderId, string address)
        {
            try
            {
                _orderDAO.UpdateOrderAddress(orderId, address);
            }
            catch (Exception ex)
            {
                throw new Exception("Error while updating the order address.", ex);
            }
        }
        public void UpdateOrderStatus(int orderId, OrderStatus status)
        {
            try
            {
                _orderDAO.UpdateOrderStatus(orderId, status);
            }
            catch (Exception ex)
            {
                throw new Exception("Error updating the order status.", ex);
            }
        }
        public void SetOrderDate(int orderId, DateTime orderDate)
        {
            try
            {
                _orderDAO.SetOrderDate(orderId, orderDate);
            }
            catch (Exception ex)
            {
                throw new Exception("Error while setting the order date.", ex);
            }
        }
        public void UpdateProductQuantity(int productId, int quantity)
        {
            try
            {
                _orderDAO.UpdateProductQuantity(productId, quantity);
            }
            catch (Exception ex)
            {
                throw new Exception("Error while updating product quantity", ex);
            }
        }
        public bool IsProductInCart(int productId)
        {
            try
            {
                return _orderDAO.IsProductInCart(productId);
            }
            catch (Exception ex)
            {
                throw new Exception("Error while checking if the product is in the cart.", ex);
            }
        }

    }
}
