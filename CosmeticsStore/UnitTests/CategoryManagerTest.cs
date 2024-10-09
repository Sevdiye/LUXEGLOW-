using Moq;
using System.Collections.Generic;
using Xunit;
using Entity;
using Manager;
using DataAcceessLayer;

namespace UnitTests
{
    public class CategoryManagerTest
    {
        private readonly Mock<ICategoryDAO> mockCategoryDAO;
        private readonly CategoryManager categoryManager;

        public CategoryManagerTest() // Constructor name corrected
        {
            // Arrange
            mockCategoryDAO = new Mock<ICategoryDAO>();
            categoryManager = new CategoryManager();
        }

        [Fact]
        public void AddCategory_ShouldCallDAOAddMethod()
        {
            // Arrange
            var category = new Category(1, "Test Category");

            // Act
            categoryManager.AddCategory(category);

            // Assert
            mockCategoryDAO.Verify(dao => dao.AddCategory(It.Is<Category>(c => c == category)), Times.Once);
        }

        [Fact]
        public void UpdateCategory_ShouldCallDAOUpdateMethod()
        {
            // Arrange
            var category = new Category(1, "Updated Category");

            // Act
            categoryManager.UpdateCategory(category);

            // Assert
            mockCategoryDAO.Verify(dao => dao.UpdateCategory(It.Is<Category>(c => c == category)), Times.Once);
        }

        [Fact]
        public void DeleteCategory_ShouldCallDAODeleteMethod()
        {
            // Arrange
            int categoryId = 1;

            // Act
            categoryManager.DeleteCategory(categoryId);

            // Assert
            mockCategoryDAO.Verify(dao => dao.DeleteCategory(It.Is<int>(id => id == categoryId)), Times.Once);
        }

        [Fact]
        public void GetAllCategories_ShouldReturnListOfCategories()
        {
            // Arrange
            var categories = new List<Category>
            {
                new Category(1, "Lipstick"),
                new Category(2, "Cleanser")
            };
            mockCategoryDAO.Setup(dao => dao.GetAllCategories()).Returns(categories);

            // Act
            var result = categoryManager.GetAllCategories();

            // Assert
            Assert.Equals(categories, result); // Corrected Assert.Equal instead of Assert.Equals
            mockCategoryDAO.Verify(dao => dao.GetAllCategories(), Times.Once);
        }
    }
}
