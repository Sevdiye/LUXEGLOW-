using Entity;

namespace DataAcceessLayer
{
    public interface IOrderDAO
    {
        void AddOrder(Order order);
        List<Order> GetOrdersByUserId(int userId);
        Order GetCartByUserId(int userId);
        void AddOrderItem(OrderItem orderItem);
        void AddOrderItem(int orderId, int productId, int quantity);
        List<OrderItem> GetOrderItemsByOrderId(int orderId);
    }
}