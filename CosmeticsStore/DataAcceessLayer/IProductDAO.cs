using Entity;

namespace DataAcceessLayer
{
    public interface IProductDAO
    {
        void AddProduct(Product product);
        void DeleteProduct(int productId);
        List<Makeup> GetAllMakeupProducts(int pageNumber, int pageSize, string sortBy);
        List<Product> GetAllProducts();
        List<Skincare> GetAllSkincareProducts(int pageNumber, int pageSize, string sortBy);
        Product GetProductById(int productId);
        void UpdateProduct(Product product);
        List<Product> GetMostSoldProducts();
        int GetTotalMakeupProductsCount();
        int GetTotalSkincareProductsCount();
        List<Product> GetAllProductsPaginated(int pageNumber, int pageSize);
        int GetTotalProductsCount();
        Dictionary<int, int> GetCategoryPurchaseCountByUserId(int userId);
        List<Product> GetProductsByCategory(int categoryId, int limit);
        List<Makeup> GetAllMakeupProductsWithoutPagination(string sortBy);
    }
}