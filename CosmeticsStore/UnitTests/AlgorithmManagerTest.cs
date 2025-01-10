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

   
        [TestMethod]
        public void GetMostPurchasedProducts_ShouldReturnMostSoldProducts()
        {
            // Arrange
        

            // Act
            List<Product> result = algorithmManager.GetMostPurchasedProducts();

            // Assert
            Assert.IsNotNull(result, "The result should not be null");
            Assert.AreEqual(3, result.Count, "There should be exactly 2 most purchased products");
            Assert.AreEqual("Red Lipstick", result[1].Name, "The first most purchased product should be Red Lipstick");
            Assert.AreEqual("Nude Lipstick", result[0].Name, "The second most purchased product should be Nude Lipstick");
        }

        
        [TestMethod]
        public void GetRecommendedProducts_ShouldReturnProductsBasedOnUserCategoryPurchases()
        {
            // Arrange
            var userId = 1; 
       

            // Act
            List<Product> result = algorithmManager.GetRecommendedProducts(userId);

            // Assert
            Assert.IsNotNull(result, "Recommended products should not be null");
            Assert.IsTrue(result.Count > 0, "At least one product should be recommended");
            Assert.IsTrue(result.All(p => p.Category.Name == "Lipstick"), "All recommended products should come from the Makeup category");
        }

        [TestMethod]
        public void GetRecommendedProducts_ShouldReturnMostSoldProductsWhenNoCategoryPurchaseHistory()
        {
            // Arrange
            var userId = 2; 

            // Act
            List<Product> result = algorithmManager.GetRecommendedProducts(userId);

            // Assert
            Assert.IsNotNull(result, "Recommended products should not be null.");
            Assert.IsTrue(result.Count > 0, "Recommended products should be returned.");            
            Assert.AreEqual("Red Lipstick", result[0].Name, "The most popular product should be recommended.");
            Assert.AreEqual("Nude Lipstick", result[1].Name, "The second most popular product should be recommended.");
        }

        [TestMethod]
        public void GetRecommendedProducts_ShouldReturnProductsFromMostOrderedCategoryWhenMultipleCategoriesExist()
        {
            // Arrange
            var userId = 1; 

            // Act
            List<Product> result = algorithmManager.GetRecommendedProducts(userId);

            // Assert
            Assert.IsNotNull(result, "Recommended products should not be null.");
            Assert.IsTrue(result.Count > 0, "At least one recommended product should be returned.");
            Assert.IsTrue(result.All(p => p.Category.Name == "Makeup"), "All recommended products should come from the Makeup category.");
        }

        [TestMethod]
        public void GetRecommendedProducts_ShouldReturnPopularProductsForUsersWithLessThan4Orders()
        {
            // Arrange
            var userId = 2; 

            // Act
            List<Product> result = algorithmManager.GetRecommendedProducts(userId);

            // Assert
            Assert.IsNotNull(result, "Recommended products should not be null.");
            Assert.AreEqual(3, result.Count, "User with less than 4 orders should receive exactly 3 popular products.");
            Assert.AreEqual("Red Lipstick", result[0].Name, "First most sold product should be Red Lipstick.");
            Assert.AreEqual("Nude Lipstick", result[1].Name, "Second most sold product should be Nude Lipstick.");
            Assert.AreEqual("Hydrate & Glow Moisturizer", result[2].Name, "Third most sold product should be Hydrate & Glow Moisturizer.");
        }

        [TestMethod]
        public void GetRecommendedProducts_ShouldReturnFromMostOrderedAndPopularCategoriesForUsersWithExactly4Orders()
        {
            // Arrange
            var userId = 1;

            // Act
            List<Product> result = algorithmManager.GetRecommendedProducts(userId);

            // Assert
            Assert.IsNotNull(result, "Recommended products should not be null.");
            Assert.IsTrue(result.Count > 0, "At least one product should be recommended.");
            Assert.AreEqual("Red Lipstick", result[0].Name, "The most ordered product should be recommended first.");
        }

        
        [TestMethod]
        public void GetRecommendedProducts_ShouldReturnFromMostOrderedAndSecondMostOrderedCategoriesForUsersWithMoreThan4Orders()
        {
            // Arrange
            var userId = 1; 

            // Act
            List<Product> result = algorithmManager.GetRecommendedProducts(userId);

            // Assert
            Assert.IsNotNull(result, "Recommended products should not be null.");
            Assert.IsTrue(result.Count > 0, "At least one product should be recommended.");     
            Assert.AreEqual("Red Lipstick", result[0].Name, "First most ordered product should be recommended.");
            Assert.AreEqual("Nude Lipstick", result[1].Name, "Second most ordered product should be recommended.");
        }

        [TestMethod]
        public void GetRecommendedProducts_ShouldReturnMostPopularProductsForNewUserWithNoPurchaseHistory()
        {
            // Arrange
            var userId = 3; 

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
