using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAcceessLayer;
using Entity;

namespace Manager
{
    public class CategoryManager
    {
        private ICategoryDAO categoryDAO;

        public CategoryManager(ICategoryDAO category)
        {
            this.categoryDAO = category;
        }
        
        public void AddCategory(Category category)
        {
            this.categoryDAO.AddCategory(category);
        }
        public void UpdateCategory(Category category)
        {
            this.categoryDAO.UpdateCategory(category);
        }

        public void DeleteCategory(int categoryId)
        {
            this.categoryDAO.DeleteCategory(categoryId);
        }        
        public List<Category> GetAllCategories()
        {
            return this.categoryDAO.GetAllCategories();
        }
        public Category GetCategoryById(int categoryId)
        {
            return this.categoryDAO.GetCategoryById(categoryId);
        }
        public List<Category> GetCategoriesByType(string type)
        {
            return this.categoryDAO.GetCategoriesByType(type);
        }
    }
}
