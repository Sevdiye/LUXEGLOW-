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
       // private OrderManager orderManager;

        [TestInitialize]
        public void Setup()
        {
            fakeOrderDAO = new FakeOrderDAO();
            //orderManager = new OrderManager(fakeOrderDAO);
        }
        [TestMethod]
        public void AddItemToCart_CreatesNewCart_WhenNoCartExists()
        {
            // Arrange
            int userId = 2; // Use a userId that doesn't have a cart yet
            int productId = 1; // Use a valid productId
            int quantity = 2;

            // Act
            fakeOrderDAO.AddItemToCart(userId, productId, quantity);

            // Assert
            var cart = fakeOrderDAO.GetCartByUserId(userId);
            Assert.IsNotNull(cart, "Cart should be created for the user.");
            Assert.AreEqual(1, cart.OrderItems.Count, "Cart should have one item.");
            Assert.AreEqual(quantity, cart.OrderItems.First().Quantity, "Item quantity should match the added quantity.");
        }

        [TestMethod]
        public void AddItemToCart_UpdatesCart_WhenItemAlreadyExists()
        {
            // Arrange
            int userId = 2; // Use a userId that already has a cart
            int productId = 1; // Use a valid productId
            int initialQuantity = 3;
            int additionalQuantity = 2;

            // Act
            fakeOrderDAO.AddItemToCart(userId, productId, additionalQuantity);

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
            var cart = fakeOrderDAO.GetCartByUserId(userId);

            // Assert
            Assert.IsNotNull(cart, "Cart should be found for the user.");
            Assert.AreEqual(userId, cart.User.Id, "Cart's user ID should match.");
        }

        [TestMethod]
        public void GetCartByUserId_ReturnsNull_WhenNoCartExists()
        {
            // Arrange
            int userId = 2; // This user has no cart

            // Act
            var cart = fakeOrderDAO.GetCartByUserId(userId);

            // Assert
            Assert.IsNull(cart, "Cart should be null for the user with no cart.");
        }
    }
}
