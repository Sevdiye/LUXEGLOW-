using Entity;

namespace DataAcceessLayer
{
    public interface IOrderDAO
    {
        int AddOrder(Order order);
        void AddOrderItem(OrderItem orderItem);

        void AddOrderItem(int orderId, int productId, int quantity);
        List<Order> GetOrdersByUserId(int userId);
        List<OrderItem> GetOrderItemsByOrderId(int orderId);
        Order GetCartByUserId(int userId);
    }
}