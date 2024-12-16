using Entity;

namespace DataAcceessLayer
{
    public interface IOrderDAO
    {
        int AddOrder(Order order);
        decimal CalculateTotalAmount(List<OrderItem> orderItems);
        List<Order> GetOrdersByUserId(int userId);
        Order GetCartByUserId(int userId);
        void AddOrderItem(OrderItem orderItem);
        List<OrderItem> GetOrderItemsByOrderId(int orderId);
    }
}