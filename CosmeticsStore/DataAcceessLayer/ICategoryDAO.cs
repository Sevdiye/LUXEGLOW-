using Entity;

namespace DataAcceessLayer
{
    public interface ICategoryDAO
    {
        void AddCategory(Category category);
        void DeleteCategory(int categoryId);
        List<Category> GetAllCategories();
        void UpdateCategory(Category category);
        Category GetCategoryById(int categoryId);
        List<Category> GetCategoriesByType(string type);
    }
}