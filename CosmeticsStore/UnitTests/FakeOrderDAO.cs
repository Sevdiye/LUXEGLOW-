using Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTests
{
    public class FakeOrderDAO
    {
        private List<Order> orders;
        private List<OrderItem> orderItems;

        public FakeOrderDAO()
        {
            orders = new List<Order>();
            orderItems = new List<OrderItem>();
        }

        // Simulating CreateCart method
        public Order CreateCart(int userId)
        {
            var order = new Order(1, null, DateTime.Now, 0, OrderStatus.Cart, null, new List<OrderItem>());
            orders.Add(order);
            return order;
        }

        // Simulating AddOrderItem method
        public void AddOrderItem(Order order, Product product, int quantity)
        {
            var orderItem = new OrderItem(order, product, quantity);
            orderItems.Add(orderItem);
            order.OrderItems.Add(orderItem);
            UpdateOrderTotalAmount(order);
        }

        // Simulating GetCartByUserId method
        public Order GetCartByUserId(int userId)
        {
            return orders.Find(o => o.Status == OrderStatus.Cart && o.User != null && o.User.Id == userId);
        }

        // Simulating GetOrderItemsByOrderId method
        public List<OrderItem> GetOrderItemsByOrderId(int orderId)
        {
            return orderItems.FindAll(oi => oi.Order.Id == orderId);
        }

        // Simulating UpdateOrderTotalAmount method
        public void UpdateOrderTotalAmount(Order order)
        {
            decimal totalAmount = 0;
            foreach (var item in order.OrderItems)
            {
                totalAmount += item.Product.Price * item.Quantity;
            }
          //  order.SetTotalAmount(totalAmount);
        }

        // Simulating GetOrdersByUserId method
        public List<Order> GetOrdersByUserId(int userId)
        {
            return orders.FindAll(o => o.User.Id == userId);
        }

        // Simulating GetProductCategoryPurchaseCount method
        public Dictionary<string, int> GetProductCategoryPurchaseCount()
        {
            var categoryCount = new Dictionary<string, int>();

            foreach (var orderItem in orderItems)
            {
                string category = orderItem.Product.Category.Name;
                if (categoryCount.ContainsKey(category))
                {
                    categoryCount[category]++;
                }
                else
                {
                    categoryCount[category] = 1;
                }
            }

            return categoryCount;
        }

        // Simulating GetAllOrders method
        public List<Order> GetAllOrders()
        {
            return orders;
        }
    }
}
