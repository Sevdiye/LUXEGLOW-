using Microsoft.VisualStudio.TestTools.UnitTesting;
using UnitTest; // Namespace where FakeCategoryDAO is located
using Entity;
using System.Collections.Generic;
using Manager;

namespace UnitTests
{
    [TestClass]
    public class CategoryManagerTests
    {
        private FakeCategoryDAO fakeCategoryDAO;
        private CategoryManager categoryManager;

        [TestInitialize]
        public void Setup()
        {
            fakeCategoryDAO = new FakeCategoryDAO();
            categoryManager = new CategoryManager(fakeCategoryDAO);

            // Adding fake data to simulate real database state
            fakeCategoryDAO.AddCategory(new Category(1, "Lipstick", "Makeup"));
            fakeCategoryDAO.AddCategory(new Category(2, "Foundation", "Makeup"));
            fakeCategoryDAO.AddCategory(new Category(3, "Moisturizer", "Skincare"));
        }

        [TestMethod]
        public void AddCategory_ShouldAddCategoryToDAO()
        {
            // Arrange
            Category category = new Category(4, "Mascara", "Makeup");

            // Act
            categoryManager.AddCategory(category);

            // Assert
            var categories = fakeCategoryDAO.GetAllCategories();
            Assert.AreEqual(4, categories.Count); // Now there should be 4 categories
            Assert.AreEqual("Mascara", categories[3].Name); // Verify the new category was added
        }

        [TestMethod]
        public void UpdateCategory_ShouldUpdateCategoryInDAO()
        {
            // Arrange
            Category updatedCategory = new Category(2, "Liquid Foundation", "Makeup");

            // Act
            categoryManager.UpdateCategory(updatedCategory);

            // Assert
            var categories = fakeCategoryDAO.GetAllCategories();
            Assert.AreEqual(3, categories.Count); // There should still be 3 categories
            Assert.AreEqual("Liquid Foundation", categories[1].Name); // Verify the category was updated
        }

        [TestMethod]
        public void DeleteCategory_ShouldRemoveCategoryFromDAO()
        {
            // Arrange
            // Initial category count is 3, we will delete the category with Id = 1
            int categoryId = 1;

            // Act
            categoryManager.DeleteCategory(categoryId);

            // Assert
            var categories = fakeCategoryDAO.GetAllCategories();
            Assert.AreEqual(2, categories.Count); // There should be only 2 categories left
        }

        [TestMethod]
        public void GetAllCategories_ShouldReturnAllCategories()
        {
            // Act
            List<Category> categories = categoryManager.GetAllCategories();

            // Assert
            Assert.AreEqual(3, categories.Count); // Ensure all 3 categories are returned
        }

        [TestMethod]
        public void GetCategoryById_ShouldReturnCorrectCategory()
        {
            // Act
            Category result = categoryManager.GetCategoryById(2);

            // Assert
            Assert.IsNotNull(result); // Ensure the category is found
            Assert.AreEqual("Foundation", result.Name); // Verify the category's name
        }
    }
}
