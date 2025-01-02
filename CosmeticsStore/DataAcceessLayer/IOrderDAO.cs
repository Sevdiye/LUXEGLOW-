using System.Collections.Generic;
using Entity;

namespace DataAcceessLayer
{
    public interface IOrderDAO
    {
        // Methods for creating and managing the cart
        Order CreateCart(int userId);
        void AddOrderItem(Order order, Product product, int quantity);
        Order GetCartByUserId(int userId);
        void UpdateOrderTotalAmount(Order order);

        // Fetch all orders for a specific user, excluding the cart status
        List<Order> GetOrdersByUserId(int userId); // Fetch orders except for the ones with 'Cart' status

        // Methods for analyzing purchase data
        Dictionary<string, int> GetProductCategoryPurchaseCount(); // Fetch purchase count by product category
        List<Order> GetAllOrders(); // Fetch all orders in the system
        Order GetOrderById(int orderId);
        List<OrderItem> GetOrderItemsByOrderId(int orderId);
        bool CancelOrder(int orderId);
    }
}
