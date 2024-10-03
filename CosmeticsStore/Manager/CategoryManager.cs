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
        private readonly ICategoryDAO categoryDAO;

        public CategoryManager()
        {
            this.categoryDAO = new CategoryDAO();
        }

        
        public void AddCategory(Category category)
        {
            categoryDAO.AddCategory(category);
        }

       
        public void UpdateCategory(Category category)
        {
            categoryDAO.UpdateCategory(category);
        }

        
        public void DeleteCategory(int categoryId)
        {
            categoryDAO.DeleteCategory(categoryId);
        }

        
        public List<Category> GetAllCategories()
        {
            return categoryDAO.GetAllCategories();
        }
    }
}
