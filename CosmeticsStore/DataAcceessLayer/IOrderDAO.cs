using System.Collections.Generic;
using Entity;

namespace DataAcceessLayer
{
    public interface IOrderDAO
    {
        // Existing methods
        Order CreateCart(int userId);
        void AddOrderItem(Order order, Product product, int quantity);
        Order GetCartByUserId(int userId);
        List<OrderItem> GetOrderItemsByOrderId(int orderId);
        void UpdateOrderTotalAmount(Order order);

        // New methods for fetching orders
        List<Order> GetOrdersByUserId(int userId); // Fetch all orders for a specific user
        Dictionary<string, int> GetProductCategoryPurchaseCount(); // Fetch purchase count by product category
        List<Order> GetAllOrders(); // Fetch all orders in the system

       
    }
}
