using Entity;

namespace DataAcceessLayer
{
    public interface IOrderDAO
    {
        void AddOrder(Order order);
        void AddOrderItem(OrderItem orderItem);
        List<Order> GetOrdersByUserId(int userId);
        Order GetCartByUserId(int userId);
    }
}