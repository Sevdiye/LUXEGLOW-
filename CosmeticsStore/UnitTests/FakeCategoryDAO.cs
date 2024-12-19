using System.Collections.Generic;
using System.Linq;
using DataAcceessLayer;
using Entity;

namespace UnitTest
{
    public class FakeCategoryDAO : ICategoryDAO
    {
        // Simulating an in-memory list to hold categories
        private List<Category> categories = new List<Category>();

        // Add a new category to the fake "database"
        public void AddCategory(Category category)
        {
            // Add a new instance of Category to the list (immutable)
            categories.Add(new Category(category.Id, category.Name, category.Type));
        }

        // Update an existing category in the fake "database"
        public void UpdateCategory(Category category)
        {
            // Find the existing category by ID
            var existingCategory = categories.FirstOrDefault(c => c.Id == category.Id);

            if (existingCategory != null)
            {
                // Remove the old category and add a new one (create a new instance)
                categories.Remove(existingCategory);
                categories.Add(new Category(category.Id, category.Name, category.Type)); // New instance with updated data
            }
        }

        // Delete a category from the fake "database"
        public void DeleteCategory(int categoryId)
        {
            // Find the category by ID and remove it from the list
            var existingCategory = categories.FirstOrDefault(c => c.Id == categoryId);
            if (existingCategory != null)
            {
                categories.Remove(existingCategory);
            }
        }

        // Get all categories from the fake "database"
        public List<Category> GetAllCategories()
        {
            // Return a copy of the list of categories to prevent external modification
            return categories.ToList();
        }

        // Get a category by its ID from the fake "database"
        public Category GetCategoryById(int categoryId)
        {
            // Return the category if found, otherwise return null
            return categories.FirstOrDefault(c => c.Id == categoryId);
        }
    }
}
