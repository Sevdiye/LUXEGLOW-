using System.Collections.Generic;
using System.Linq;
using DataAcceessLayer;
using Entity;

namespace UnitTest
{
    public class FakeCategoryDAO : ICategoryDAO
    {
   
        private List<Category> categories = new List<Category>();

        public void AddCategory(Category category)
        {
            categories.Add(new Category(category.Id, category.Name, category.Type));
        }

        public void UpdateCategory(Category category)
        {
            var existingCategory = categories.FirstOrDefault(c => c.Id == category.Id);

            if (existingCategory != null)
            {
                categories.Remove(existingCategory);
                categories.Add(new Category(category.Id, category.Name, category.Type));
            }
        }

        public void DeleteCategory(int categoryId)
        {
            var existingCategory = categories.FirstOrDefault(c => c.Id == categoryId);
            if (existingCategory != null)
            {
                categories.Remove(existingCategory);
            }
        }
        public List<Category> GetAllCategories()
        {
            return categories.ToList();
        }

        public Category GetCategoryById(int categoryId)
        {

            return categories.FirstOrDefault(c => c.Id == categoryId);
        }
        public List<Category> GetCategoriesByType(string type)
        {
            return categories.Where(c => c.Type.Equals(type, System.StringComparison.OrdinalIgnoreCase)).ToList();
        }
    }
}
