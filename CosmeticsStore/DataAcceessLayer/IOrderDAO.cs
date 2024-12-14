using Entity;

namespace DataAcceessLayer
{
    public interface IOrderDAO
    {
        int AddOrder(Order order);

        // Adds an item to an order
        void AddOrderItem(OrderItem orderItem);

        // Adds an order item by orderId, productId, and quantity
        void AddOrderItem(int orderId, int productId, int quantity);

        // Retrieves orders by a user ID
        List<Order> GetOrdersByUserId(int userId);

        // Retrieves an order by its ID
        List<OrderItem> GetOrderItemsByOrderId(int orderId);

        // Retrieves the cart for a user (an order with the 'Cart' status)
        Order GetCartByUserId(int userId);
    }
}