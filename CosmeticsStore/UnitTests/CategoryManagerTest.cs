using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Manager;
using Entity;
using DataAcceessLayer;
using System.Collections.Generic;


namespace UnitTests
{
    public class CategoryManagerTest
    {
        [TestClass]
        public class CategoryManagerTests
        {
            private Mock<ICategoryDAO> mockCategoryDAO;
            private CategoryManager categoryManager;

            [TestInitialize]
            public void Setup()
            {
                mockCategoryDAO = new Mock<ICategoryDAO>();
                categoryManager = new CategoryManager(mockCategoryDAO.Object);
            }

            [TestMethod]
            public void AddCategory_ShouldCallAddCategoryOnDAO()
            {
                // Arrange
                var category = new Category(1, "Lipstick", "Makeup");

                // Act
                categoryManager.AddCategory(category);

                // Assert
                mockCategoryDAO.Verify(dao => dao.AddCategory(It.Is<Category>(c => c == category)), Times.Once);
            }

            [TestMethod]
            public void UpdateCategory_ShouldCallUpdateCategoryOnDAO()
            {
                // Arrange
                var category = new Category(1, "Foundation", "Makeup");

                // Act
                categoryManager.UpdateCategory(category);

                // Assert
                mockCategoryDAO.Verify(dao => dao.UpdateCategory(It.Is<Category>(c => c == category)), Times.Once);
            }

            [TestMethod]
            public void DeleteCategory_ShouldCallDeleteCategoryOnDAO()
            {
                // Arrange
                int categoryId = 1;

                // Act
                categoryManager.DeleteCategory(categoryId);

                // Assert
                mockCategoryDAO.Verify(dao => dao.DeleteCategory(categoryId), Times.Once);
            }

            [TestMethod]
            public void GetAllCategories_ShouldReturnListOfCategories()
            {
                // Arrange
                var categories = new List<Category>
            {
                new Category(1, "Moisturizer", "Skincare"),
                new Category(2, "Lipstick", "Makeup")
            };
                mockCategoryDAO.Setup(dao => dao.GetAllCategories()).Returns(categories);

                // Act
                var result = categoryManager.GetAllCategories();

                // Assert
                Assert.AreEqual(categories.Count, result.Count);
                CollectionAssert.AreEqual(categories, result);
            }

            [TestMethod]
            public void GetCategoryById_ShouldReturnCorrectCategory()
            {
                // Arrange
                var category = new Category(1, "Lipstick", "Makeup");
                mockCategoryDAO.Setup(dao => dao.GetCategoryById(1)).Returns(category);

                // Act
                var result = categoryManager.GetCategoryById(1);

                // Assert
                Assert.IsNotNull(result);
                Assert.AreEqual(category.Id, result.Id);
                Assert.AreEqual(category.Name, result.Name);
                Assert.AreEqual(category.Type, result.Type);
            }

            [TestMethod]
            public void GetCategoryById_ShouldReturnNullIfNotFound()
            {
                // Arrange
                mockCategoryDAO.Setup(dao => dao.GetCategoryById(It.IsAny<int>())).Returns((Category)null);

                // Act
                var result = categoryManager.GetCategoryById(99);

                // Assert
                Assert.IsNull(result);
            }

        }
    }
}
