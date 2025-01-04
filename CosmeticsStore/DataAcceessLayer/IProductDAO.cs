using Entity;

namespace DataAcceessLayer
{
    public interface IProductDAO
    {
        void AddProduct(Product product);
        void DeleteProduct(int productId);
        // List<Makeup> GetAllMakeupProducts();
        List<Makeup> GetAllMakeupProducts(int pageNumber, int pageSize, string sortBy);
        List<Product> GetAllProducts();
        List<Skincare> GetAllSkincareProducts(int pageNumber, int pageSize, string sortBy);

        Product GetProductById(int productId);
        void UpdateProduct(Product product);
        List<Product> GetProductsByCategory(string categoryName); 
        List<Product> GetMostSoldProducts();
        int GetTotalMakeupProductsCount();
        int GetTotalSkincareProductsCount();
        List<Product> GetAllProductsPaginated(int pageNumber, int pageSize);
        int GetTotalProductsCount();


    }
}