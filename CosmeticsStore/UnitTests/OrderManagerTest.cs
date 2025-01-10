using Entity;
using Manager;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnitTest;

namespace UnitTests
{
    [TestClass]
    public class OrderManagerTest
    {
        private FakeOrderDAO fakeOrderDAO;
        private OrderManager orderManager;

        [TestInitialize]
        public void Setup()
        {
            fakeOrderDAO = new FakeOrderDAO();
            orderManager = new OrderManager(fakeOrderDAO);
        }

        [TestMethod]
        public void AddItemToCart_CreatesNewCart_WhenNoCartExists()
        {
            // Arrange
            int userId = 2;
            int productId = 1;
            int quantity = 2;

            // Act
            orderManager.AddItemToCart(userId, productId, quantity);

            // Assert
            Order cart = fakeOrderDAO.GetCartByUserId(userId);
            Assert.IsNotNull(cart, "Cart should be created for the user.");
            Assert.AreEqual(1, cart.OrderItems.Count, "Cart should have one item.");
            Assert.AreEqual(quantity, cart.OrderItems.First().Quantity, "Item quantity should match the added quantity.");
        }

        [TestMethod]
        public void AddItemToCart_UpdatesCart_WhenItemAlreadyExists()
        {
            // Arrange
            int userId = 2;
            int productId = 1;
            int initialQuantity = 3;
            int additionalQuantity = 2;

            // Act
            orderManager.AddItemToCart(userId, productId, additionalQuantity);

            // Assert
            var cart = fakeOrderDAO.GetCartByUserId(userId);
            var orderItem = cart.OrderItems.FirstOrDefault(oi => oi.Product.Id == productId);
            Assert.IsNotNull(orderItem, "Cart should have the product.");
            Assert.AreEqual(initialQuantity + additionalQuantity, orderItem.Quantity, "Item quantity should be updated.");
        }

        [TestMethod]
        public void GetCartByUserId_ReturnsCorrectCart()
        {
            // Arrange
            int userId = 2;

            // Act
            Order cart = orderManager.GetCartByUserId(userId);

            // Assert
            Assert.IsNotNull(cart, "Cart should be found for the user.");
            Assert.AreEqual(userId, cart.User.Id, "Cart's user ID should match.");
        }

        [TestMethod]
        public void GetCartByUserId_ReturnsNull_WhenNoCartExists()
        {
            // Arrange
            int userId = 2;

            // Act
            Order cart = orderManager.GetCartByUserId(userId);

            // Assert
            Assert.IsNull(cart, "Cart should be null for the user with no cart.");
        }

        [TestMethod]
        public void GetOrdersByUserId_ReturnsCorrectOrders()
        {
            // Arrange
            int userId = 1;
            int expectedOrderCount = 1;

            // Act
            List<Order> orders = orderManager.GetOrdersByUserId(userId);

            // Assert
            Assert.AreEqual(expectedOrderCount, orders.Count, "The user should have the correct number of orders.");
        }

        [TestMethod]
        public void GetProductCategoryPurchaseCount_ReturnsCorrectCategoryCounts()
        {
            // Arrange
            int userId = 2;
            orderManager.AddItemToCart(userId, 1, 2); 
            orderManager.AddItemToCart(userId, 2, 3); 
            orderManager.AddItemToCart(userId, 3, 1); 
            // Act
            Dictionary<string,int> categoryCount = orderManager.GetProductCategoryPurchaseCount();

            // Assert
            Assert.IsTrue(categoryCount.ContainsKey("Lipstick"), "Lipstick category should be found in the count.");
            Assert.AreEqual(18, categoryCount["Lipstick"], "The count for Lipstick category should be 5.");
            Assert.IsTrue(categoryCount.ContainsKey("Serum"), "Cleanser category should be found in the count.");
            Assert.AreEqual(1, categoryCount["Serum"], "The count for Cleanser category should be 1.");
        }

        [TestMethod]
        public void CancelOrder_UpdatesOrderStatusToCancelled()
        {
            // Arrange
            int orderId = 1;

            // Act
            orderManager.CancelOrder(orderId);

            // Assert
            Order order = fakeOrderDAO.GetOrderById(orderId);
            Assert.IsNotNull(order, "Order should be found.");
            Assert.AreEqual(OrderStatus.Cancelled, order.Status, "The order status should be updated to Cancelled.");
        }

        [TestMethod]
        public void RemoveOrderItem_RemovesItemAndUpdatesTotalAmount()
        {
            // Arrange
            int orderId = 1;
            int productId = 1;

            // Act
            orderManager.RemoveOrderItem(orderId, productId);

            // Assert
            Order order = fakeOrderDAO.GetOrderById(orderId);
            Assert.IsNotNull(order, "Order should be found.");
            Assert.AreEqual(2, order.OrderItems.Count, "Order should have one less item.");
        }

        [TestMethod]
        public void UpdateOrderTotalAmount_UpdatesTotalAmountCorrectly()
        {
            // Arrange
            int orderId = 1;

            // Act
            orderManager.UpdateOrderTotalAmount(orderId);

            // Assert
            Order order = fakeOrderDAO.GetOrderById(orderId);
            Assert.IsNotNull(order, "Order should be found.");
            Assert.AreEqual(50.99m, order.TotalAmount, "The total amount should be updated correctly.");
        }

        [TestMethod]
        public void UpdateOrderAddress_UpdatesAddressCorrectly()
        {
            // Arrange
            int orderId = 1;
            string newAddress = "456 New St";

            // Act
            orderManager.UpdateOrderAddress(orderId, newAddress);

            // Assert
            Order order = fakeOrderDAO.GetOrderById(orderId);
            Assert.IsNotNull(order, "Order should be found.");
            Assert.AreEqual(newAddress, order.Address, "The order address should be updated correctly.");
        }

        [TestMethod]
        public void UpdateOrderStatus_UpdatesStatusCorrectly()
        {
            // Arrange
            int orderId = 1;
            OrderStatus newStatus = OrderStatus.Shipped;

            // Act
            orderManager.UpdateOrderStatus(orderId, newStatus);

            // Assert
            Order order = fakeOrderDAO.GetOrderById(orderId);
            Assert.IsNotNull(order, "Order should be found.");
            Assert.AreEqual(newStatus, order.Status, "The order status should be updated to 'Shipped'.");
        }

        [TestMethod]
        public void UpdateOrderItemQuantity_UpdatesQuantityCorrectly()
        {
            // Arrange
            int orderId = 1;
            int productId = 1;
            int newQuantity = 5;

            // Act
            orderManager.UpdateOrderItemQuantity(orderId, productId, newQuantity);

            // Assert
            Order order = fakeOrderDAO.GetOrderById(orderId);
            OrderItem orderItem = order.OrderItems.FirstOrDefault(oi => oi.Product.Id == productId);
            Assert.IsNotNull(orderItem, "Order item should be found.");
            Assert.AreEqual(newQuantity, orderItem.Quantity, "Order item quantity should be updated.");
        }
    }
}

