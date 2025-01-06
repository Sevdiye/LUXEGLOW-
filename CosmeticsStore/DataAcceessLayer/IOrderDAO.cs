using Entity;
using System.Data.SqlClient;

namespace DataAcceessLayer
{
    public interface IOrderDAO
    {
        void AddItemToCart(int userId, int productId, int quantity);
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
        void UpdateProductQuantity(int productId, int quantity);
        int GetOrderCountByUserId(int userId);

    }
}