using Entity;

namespace DataAcceessLayer
{
    public interface IProductDAO
    {
        void AddProduct(Product product);
        void DeleteProduct(int productId);
        List<Makeup> GetAllMakeupProducts();
        List<Product> GetAllProducts();
        List<Skincare> GetAllSkincareProducts();
        Product GetProductById(int productId);
        void UpdateProduct(Product product);
        // New method for fetching products by category
        List<Product> GetProductsByCategory(string categoryName); // Fetch products by category name
        List<Product> GetMostSoldProducts();
    }
}