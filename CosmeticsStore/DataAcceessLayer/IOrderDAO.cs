using Entity;

namespace DataAcceessLayer
{
    public interface IOrderDAO
    {
        void AddOrderItem(Order order, Product product, int quantity);
        void CancelOrder(int orderId);
        List<Order> GetAllOrders();
        Order GetCartByUserId(int userId);
        Order GetOrderById(int orderId);
        List<OrderItem> GetOrderItemsByOrderId(int orderId);
        List<Order> GetOrdersByUserId(int userId);
        Dictionary<string, int> GetProductCategoryPurchaseCount();
        void RemoveOrderItem(int orderId, int productId);
        void UpdateOrderItemQuantity(int orderId, int productId, int newQuantity);
        void UpdateOrderTotalAmount(int orderId);
       // void UpdateOrderTotalAmount(Order order);
        void UpdateOrderAddress(int orderId, string address);
        void UpdateOrderStatus(int orderId, OrderStatus status);
        void SetOrderDate(int orderId, DateTime orderDate);


    }
}