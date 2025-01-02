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

        // Create a new cart for a user
        public Order CreateCart(int userId)
        {
            try
            {
                return _orderDAO.CreateCart(userId);
            }
            catch (Exception ex)
            {
                throw new Exception("Error while creating the cart.", ex);
            }
        }

        // Add an item to the user's cart
        public void AddItemToCart(Order order, Product product, int quantity)
        {
            try
            {
                _orderDAO.AddOrderItem(order, product, quantity);
            }
            catch (Exception ex)
            {
                throw new Exception("Error while adding an item to the cart.", ex);
            }
        }

        // Get the active cart for a user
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

        // Update the total amount for the order
        public void UpdateTotalAmount(Order order)
        {
            try
            {
                _orderDAO.UpdateOrderTotalAmount(order);
            }
            catch (Exception ex)
            {
                throw new Exception("Error while updating the total amount of the order.", ex);
            }
        }

        // Finalize the cart and change its status to 'Completed'
        public void Checkout(Order order)
        {
            try
            {
                if (order.Status != OrderStatus.Cart)
                {
                    throw new InvalidOperationException("Cannot checkout an order that is not in the cart state.");
                }

                // Use the UpdateStatus method to change the status
               // order.UpdateStatus(OrderStatus.Delivered);

                // Ensure the total amount is updated before completing the order
                UpdateTotalAmount(order);

                // Additional tasks can be performed here (e.g., reducing stock, sending confirmation emails).
            }
            catch (Exception ex)
            {
                throw new Exception("Error while checking out the order.", ex);
            }
        }

        // Fetch all orders for a specific user, excluding the cart status
        public List<Order> GetOrdersByUserId(int userId)
        {
            try
            {
                return _orderDAO.GetOrdersByUserId(userId);
            }
            catch (Exception ex)
            {
                throw new Exception("Error while retrieving orders for the user.", ex);
            }
        }

        // Fetch purchase count by product category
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

        // Fetch all orders in the system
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

        // Retrieve order items for a specific order
        public List<OrderItem> GetOrderItemsByOrderId(int orderId)
        {
            try
            {
                return _orderDAO.GetOrderItemsByOrderId(orderId);
            }
            catch (Exception ex)
            {
                throw new Exception("Error while retrieving order items.", ex);
            }
        }

        // Fetch an order by its ID (optional, if needed)
        public Order GetOrderById(int orderId)
        {
            try
            {
                return _orderDAO.GetOrderById(orderId); // Ensure that IOrderDAO interface has the method defined
            }
            catch (Exception ex)
            {
                throw new Exception("Error while retrieving order by ID.", ex);
            }
        }
        public bool CancelOrder(int orderId)
        {
            try
            {
                // Check if the order exists and its current status is "Pending"
                var order = _orderDAO.GetOrderById(orderId);
                if (order == null || order.Status.ToString() != "Pending")
                {
                    // If order does not exist or is not pending, cancellation is not allowed
                    return false;
                }

                // Call DAO to update the order status to "Cancelled"
                bool isCancelled = _orderDAO.CancelOrder(orderId);

                return isCancelled;
            }
            catch (Exception ex)
            {
                throw new Exception("Error while canceling the order.", ex);
            }
        }
    }
}

