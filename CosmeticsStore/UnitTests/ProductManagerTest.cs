using Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Manager;

namespace UnitTests
{
    [TestClass]
    public class ProductManagerTest
    {
        private FakeProductDAO fakeProductDAO;
        private ProductManager productManager;

        [TestInitialize]
        public void Setup()
        {
            fakeProductDAO = new FakeProductDAO();
            productManager = new ProductManager(fakeProductDAO);
        }

        [TestMethod]
        public void AddProduct_ShouldAddProductToDAO()
        {
            // Arrange
            Makeup newProduct = new Makeup(13, "New Lipstick", 15.99m, "A new soft matte lipstick", fakeProductDAO.GetAllProducts()[0].Category, 50, "Makeup", "Pink", FinishType.Matte, Coverage.Full, null);

            // Act
            productManager.AddProduct(newProduct);

            // Assert
            List<Product> products = fakeProductDAO.GetAllProducts();
            Assert.AreEqual(13, products.Count); 
            Assert.AreEqual("New Lipstick", products.Last().Name); 
        }

        [TestMethod]
        public void DeleteProduct_ShouldRemoveProductFromDAO()
        {
            // Arrange
            int productId = 1;

            // Act
            productManager.DeleteProduct(productId);

            // Assert
            List<Product> products = fakeProductDAO.GetAllProducts();
            Assert.AreEqual(11, products.Count); 
            Assert.IsNull(fakeProductDAO.GetProductById(productId)); 
        }

        [TestMethod]
        public void UpdateProduct_ShouldUpdateProductInDAO()
        {
            // Arrange
            Makeup updatedProduct = new Makeup(2, "Updated Lipstick", 19.99m, "Nude lipstick with glossy finish", fakeProductDAO.GetAllProducts()[1].Category, 30, "Makeup", "Beige", FinishType.Glossy, Coverage.Sheer, null);

            // Act
            productManager.UpdateProduct(updatedProduct);

            // Assert
            Product product = fakeProductDAO.GetProductById(2);
            Assert.IsNotNull(product);
            Assert.AreEqual("Updated Lipstick", product.Name);
            Assert.AreEqual("Nude lipstick with glossy finish", product.Description); 
        }

        [TestMethod]
        public void GetAllProducts_ShouldReturnAllProducts()
        {
            // Act
            List<Product> products = productManager.GetAllProducts();

            // Assert
            Assert.AreEqual(12, products.Count); 
        }

        [TestMethod]
        public void GetProductById_ShouldReturnCorrectProduct()
        {
            // Act
            Product product = productManager.GetProductById(3);

            // Assert
            Assert.IsNotNull(product);
            Assert.AreEqual("Hydrate & Glow Moisturizer", product.Name); 
        }

        [TestMethod]
        public void GetAllMakeupProducts_ShouldReturnOnlyMakeupProducts()
        {
            // Act
            List<Makeup> makeupProducts = productManager.GetAllMakeupProducts(1, 10, "PriceAsc");

            // Assert
            Assert.AreEqual(6, makeupProducts.Count); 
            Assert.IsTrue(makeupProducts.All(p => p is Makeup)); 
        }

        [TestMethod]
        public void GetAllSkincareProducts_ShouldReturnOnlySkincareProducts()
        {
            // Act
            List<Skincare> skincareProducts = productManager.GetAllSkincareProducts(1, 10, "PriceAsc");

            // Assert
            Assert.AreEqual(6, skincareProducts.Count); 
            Assert.IsTrue(skincareProducts.All(p => p is Skincare)); 
        }

        [TestMethod]
        public void GetMostSoldProducts_ShouldReturnTop8Products()
        {
            // Arrange
            List<Product> mostSoldProducts = fakeProductDAO.GetMostSoldProducts();

            // Act
            List<Product> result = fakeProductDAO.GetMostSoldProducts();

            // Assert
            Assert.AreEqual(8, result.Count); 
            Assert.IsTrue(result.OrderByDescending(p => p.Quantity).SequenceEqual(result), "Products are not sorted by quantity sold.");
        }


        [TestMethod]
        public void GetProductsByCategory_ShouldReturnProductsFromSpecificCategory()
        {
            // Act
            int categoryId = 1;
            List<Product> products = fakeProductDAO.GetProductsByCategory(categoryId, 3);

            // Assert
            Assert.AreEqual(3, products.Count);
            Assert.IsTrue(products.All(p => p.Category.Id == categoryId));
        }
        [TestMethod]
        public void GetCategoryPurchaseCountByUserId_ShouldReturnPurchaseCountsForCategories()
        {
            // Act
            Dictionary<int,int> purchaseCounts = fakeProductDAO.GetCategoryPurchaseCountByUserId(1);

            // Assert
            Assert.AreEqual(2, purchaseCounts.Count); 
            Assert.AreEqual(5, purchaseCounts[1]); 
            Assert.AreEqual(3, purchaseCounts[2]); 
        }
    }
}
