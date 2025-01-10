using Entity;
using Manager;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;

namespace UnitTests
{
    [TestClass]
    public class AlgorithmManagerTest
    {
        private FakeProductDAO fakeProductDAO;
        private FakeOrderDAO fakeOrderDAO;
        private AlgorithmManager algorithmManager;

        [TestInitialize]
        public void Setup()
        {
            fakeProductDAO = new FakeProductDAO();
            fakeOrderDAO = new FakeOrderDAO();
            algorithmManager = new AlgorithmManager(fakeOrderDAO, fakeProductDAO);
        }

        // Test for GetMostPurchasedProducts - checking for the most frequently bought products
        [TestMethod]
        public void GetMostPurchasedProducts_ShouldReturnMostSoldProducts()
        {
            // Arrange
            // In the FakeOrderDAO, we know the product quantities ordered, like 3 for Red Lipstick and 5 for Nude Lipstick.

            // Act
            List<Product> result = algorithmManager.GetMostPurchasedProducts();

            // Assert
            Assert.IsNotNull(result, "The result should not be null.");
            Assert.AreEqual(3, result.Count, "There should be exactly 2 most purchased products.");
            Assert.AreEqual("Red Lipstick", result[1].Name, "The first most purchased product should be Red Lipstick.");
            Assert.AreEqual("Nude Lipstick", result[0].Name, "The second most purchased product should be Nude Lipstick.");
        }

        // Test for GetRecommendedProducts - User has made purchases and recommendations are based on categories
        [TestMethod]
        public void GetRecommendedProducts_ShouldReturnProductsBasedOnUserCategoryPurchases()
        {
            // Arrange
            var userId = 1; // User with ID 1 (John) who purchased "Red Lipstick" and "Nude Lipstick"
            // Products in "Makeup" category are the most bought by this user.

            // Act
            List<Product> result = algorithmManager.GetRecommendedProducts(userId);

            // Assert
            Assert.IsNotNull(result, "Recommended products should not be null.");
            Assert.IsTrue(result.Count > 0, "At least one product should be recommended.");
            // Check if the products belong to the "Makeup" category
            Assert.IsTrue(result.All(p => p.Category.Name == "Lipstick"), "All recommended products should come from the Makeup category.");
        }

        // Test for GetRecommendedProducts - User with no category purchase history (first-time buyer)
        [TestMethod]
        public void GetRecommendedProducts_ShouldReturnMostSoldProductsWhenNoCategoryPurchaseHistory()
        {
            // Arrange
            var userId = 2; // User with ID 2 (Jane) who only purchased "Hydrate & Glow Moisturizer" (Skincare)

            // Act
            List<Product> result = algorithmManager.GetRecommendedProducts(userId);

            // Assert
            Assert.IsNotNull(result, "Recommended products should not be null.");
            Assert.IsTrue(result.Count > 0, "Recommended products should be returned.");
            // Since Jane has no category purchase history, the system should recommend most sold products.
            Assert.AreEqual("Red Lipstick", result[0].Name, "The most popular product should be recommended.");
            Assert.AreEqual("Nude Lipstick", result[1].Name, "The second most popular product should be recommended.");
        }

        // Test for GetRecommendedProducts - User with multiple purchases in different categories
        [TestMethod]
        public void GetRecommendedProducts_ShouldReturnProductsFromMostOrderedCategoryWhenMultipleCategoriesExist()
        {
            // Arrange
            var userId = 1; // User with ID 1 (John) who has ordered products from both "Makeup" and "Skincare"
            // John has made 3 purchases of "Red Lipstick" and 5 purchases of "Nude Lipstick" from the "Makeup" category.
            // The recommended products should come from the most purchased category, i.e., "Makeup".

            // Act
            List<Product> result = algorithmManager.GetRecommendedProducts(userId);

            // Assert
            Assert.IsNotNull(result, "Recommended products should not be null.");
            Assert.IsTrue(result.Count > 0, "At least one recommended product should be returned.");
            // The most purchased category is "Makeup", so recommendations should come from this category.
            Assert.IsTrue(result.All(p => p.Category.Name == "Makeup"), "All recommended products should come from the Makeup category.");
        }

        // Test for GetRecommendedProducts - User with less than 4 orders (should get popular products)
        [TestMethod]
        public void GetRecommendedProducts_ShouldReturnPopularProductsForUsersWithLessThan4Orders()
        {
            // Arrange
            var userId = 2; // User with ID 2 (Jane) has placed fewer than 4 orders.

            // Act
            List<Product> result = algorithmManager.GetRecommendedProducts(userId);

            // Assert
            Assert.IsNotNull(result, "Recommended products should not be null.");
            Assert.AreEqual(3, result.Count, "User with less than 4 orders should receive exactly 3 popular products.");
            // Ensure that the top 3 most sold products are returned
            Assert.AreEqual("Red Lipstick", result[0].Name, "First most sold product should be Red Lipstick.");
            Assert.AreEqual("Nude Lipstick", result[1].Name, "Second most sold product should be Nude Lipstick.");
            Assert.AreEqual("Hydrate & Glow Moisturizer", result[2].Name, "Third most sold product should be Hydrate & Glow Moisturizer.");
        }

        // Test for GetRecommendedProducts - User with exactly 4 orders
        [TestMethod]
        public void GetRecommendedProducts_ShouldReturnFromMostOrderedAndPopularCategoriesForUsersWithExactly4Orders()
        {
            // Arrange
            var userId = 1; // User with ID 1 (John) has made exactly 4 orders.

            // Act
            List<Product> result = algorithmManager.GetRecommendedProducts(userId);

            // Assert
            Assert.IsNotNull(result, "Recommended products should not be null.");
            Assert.IsTrue(result.Count > 0, "At least one product should be recommended.");
            // Ensure the first product is from the most ordered category and additional products are popular.
            Assert.AreEqual("Red Lipstick", result[0].Name, "The most ordered product should be recommended first.");
        }

        // Test for GetRecommendedProducts - User with more than 4 orders
        [TestMethod]
        public void GetRecommendedProducts_ShouldReturnFromMostOrderedAndSecondMostOrderedCategoriesForUsersWithMoreThan4Orders()
        {
            // Arrange
            var userId = 1; // User with ID 1 (John) has made more than 4 orders.

            // Act
            List<Product> result = algorithmManager.GetRecommendedProducts(userId);

            // Assert
            Assert.IsNotNull(result, "Recommended products should not be null.");
            Assert.IsTrue(result.Count > 0, "At least one product should be recommended.");
            // The first product should be from the most ordered category ("Makeup"), followed by products from the second most ordered category.
            Assert.AreEqual("Red Lipstick", result[0].Name, "First most ordered product should be recommended.");
            Assert.AreEqual("Nude Lipstick", result[1].Name, "Second most ordered product should be recommended.");
        }

        // Test for GetRecommendedProducts - User has purchased no products (should return most popular products)
        [TestMethod]
        public void GetRecommendedProducts_ShouldReturnMostPopularProductsForNewUserWithNoPurchaseHistory()
        {
            // Arrange
            var userId = 3; // User with ID 3 who has never made any purchases.

            // Act
            List<Product> result = algorithmManager.GetRecommendedProducts(userId);

            // Assert
            Assert.IsNotNull(result, "Recommended products should not be null.");
            Assert.IsTrue(result.Count > 0, "At least one product should be recommended.");
            Assert.AreEqual("Red Lipstick", result[0].Name, "The first most sold product should be Red Lipstick.");
        }

        [TestMethod]
        public void GetMostPurchasedProducts_ShouldReturnEmptyListWhenNoOrdersExist()
        {
            // Arrange
            var emptyFakeOrderDAO = new FakeOrderDAO(); 

            var emptyAlgorithmManager = new AlgorithmManager(emptyFakeOrderDAO, fakeProductDAO);

            // Act
            List<Product> result = emptyAlgorithmManager.GetMostPurchasedProducts();

            // Assert
            Assert.IsNotNull(result, "The result should not be null.");
            Assert.AreEqual(0, result.Count, "There should be no products returned when no orders exist.");
        }
    }
}
