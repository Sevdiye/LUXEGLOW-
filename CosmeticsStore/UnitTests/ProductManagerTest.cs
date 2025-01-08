using Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTests
{
    [TestClass]
    public class ProductManagerTest
    {
        private FakeProductDAO fakeProductDAO;

        [TestInitialize]
        public void Setup()
        {
            fakeProductDAO = new FakeProductDAO();
        }

        [TestMethod]
        public void AddProduct_ShouldAddProductToDAO()
        {
            // Arrange
            var newProduct = new Makeup(13, "New Lipstick", 15.99m, "A new soft matte lipstick", fakeProductDAO.GetAllProducts()[0].Category, 50, "Makeup", "Pink", FinishType.Matte, Coverage.Full, null);

            // Act
            fakeProductDAO.AddProduct(newProduct);

            // Assert
            var products = fakeProductDAO.GetAllProducts();
            Assert.AreEqual(13, products.Count); // Check if product count increased
            Assert.AreEqual("New Lipstick", products.Last().Name); // Check if the new product is added
        }

        [TestMethod]
        public void DeleteProduct_ShouldRemoveProductFromDAO()
        {
            // Arrange
            var productId = 1;

            // Act
            fakeProductDAO.DeleteProduct(productId);

            // Assert
            var products = fakeProductDAO.GetAllProducts();
            Assert.AreEqual(11, products.Count); 
            Assert.IsNull(fakeProductDAO.GetProductById(productId)); 
        }

        [TestMethod]
        public void UpdateProduct_ShouldUpdateProductInDAO()
        {
            // Arrange
            var updatedProduct = new Makeup(2, "Updated Lipstick", 19.99m, "An updated description", fakeProductDAO.GetAllProducts()[1].Category, 30, "Makeup", "Beige", FinishType.Glossy, Coverage.Sheer, null);

            // Act
            fakeProductDAO.UpdateProduct(updatedProduct);

            // Assert
            var product = fakeProductDAO.GetProductById(2);
            Assert.IsNotNull(product);
            Assert.AreEqual("Updated Lipstick", product.Name); // Check updated name
            Assert.AreEqual("An updated description", product.Description); // Check updated description
        }

        [TestMethod]
        public void GetAllProducts_ShouldReturnAllProducts()
        {
            // Act
            List<Product> products = fakeProductDAO.GetAllProducts();

            // Assert
            Assert.AreEqual(12, products.Count); // Ensure there are 12 products
        }

        [TestMethod]
        public void GetProductById_ShouldReturnCorrectProduct()
        {
            // Act
            var product = fakeProductDAO.GetProductById(3);

            // Assert
            Assert.IsNotNull(product);
            Assert.AreEqual("Hydrate & Glow Moisturizer", product.Name); // Ensure it returns the correct product
        }

        [TestMethod]
        public void GetAllMakeupProducts_ShouldReturnOnlyMakeupProducts()
        {
            // Act
            var makeupProducts = fakeProductDAO.GetAllMakeupProducts(1, 10, "PriceAsc");

            // Assert
            Assert.AreEqual(6, makeupProducts.Count); 
            Assert.IsTrue(makeupProducts.All(p => p is Makeup)); 
        }

        [TestMethod]
        public void GetAllSkincareProducts_ShouldReturnOnlySkincareProducts()
        {
            // Act
            var skincareProducts = fakeProductDAO.GetAllSkincareProducts(1, 10, "PriceAsc");

            // Assert
            Assert.AreEqual(6, skincareProducts.Count); 
            Assert.IsTrue(skincareProducts.All(p => p is Skincare)); 
        }

        [TestMethod]
        public void GetMostSoldProducts_ShouldReturnTop8Products()
        {
            // Arrange
            var mostSoldProducts = fakeProductDAO.GetMostSoldProducts();

            // Act
            var result = fakeProductDAO.GetMostSoldProducts();

            // Assert
            Assert.AreEqual(8, result.Count); // Ensure top 8 products are returned
            Assert.IsTrue(result.OrderByDescending(p => p.Quantity).SequenceEqual(result), "Products are not sorted by quantity sold.");
        }


        [TestMethod]
        public void GetProductsByCategory_ShouldReturnProductsFromSpecificCategory()
        {
            // Act
            var categoryId = 1;
            var products = fakeProductDAO.GetProductsByCategory(categoryId, 3);

            // Assert
            Assert.AreEqual(3, products.Count); // Ensure it returns products from the specified category
            Assert.IsTrue(products.All(p => p.Category.Id == categoryId)); // Ensure all products are from the correct category
        }

        [TestMethod]
        public void GetCategoryPurchaseCountByUserId_ShouldReturnPurchaseCountsForCategories()
        {
            // Act
            var purchaseCounts = fakeProductDAO.GetCategoryPurchaseCountByUserId(1);

            // Assert
            Assert.AreEqual(2, purchaseCounts.Count); // Ensure there are 2 categories
            Assert.AreEqual(5, purchaseCounts[1]); // Ensure Makeup category has 5 purchases
            Assert.AreEqual(3, purchaseCounts[2]); // Ensure Skincare category has 3 purchases
        }
    }
}
