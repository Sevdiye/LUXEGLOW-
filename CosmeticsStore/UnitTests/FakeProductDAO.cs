using DataAcceessLayer;
using Entity;
using System;
using System.Collections.Generic;
using System.Linq;

namespace UnitTest
{
    public class FakeProductDAO : IProductDAO
    {
        private List<Product> products;

        public FakeProductDAO()
        {
            byte[] exampleImage = new byte[] { 255, 216, 255, 224, 0, 16, 74, 70, 73, 70, 0, 1, 0, 1, 0, 0, 0, 1, 0, 1, 0, 0, 255, 219 };
            products = new List<Product>
            {
                new Makeup(1, "Foundation", 29.99m, "Full coverage foundation", new Category(1, "Foundation","Makeup"), 100, "Makeup", "Nude", FinishType.Matte, Coverage.Full, exampleImage),
                new Skincare(2, "Moisturizer", 19.99m, "Hydrating moisturizer", new Category(2, "Moisturizer", "Skincare"), 150, "Skincare",  SkinType.Dry, "Apply daily", exampleImage),
            };
        }

        public void AddProduct(Product product)
        {
            products.Add(product);
        }

        public void DeleteProduct(int productId)
        {
            var product = products.FirstOrDefault(p => p.Id == productId);
            if (product != null)
            {
                products.Remove(product);
            }
            else
            {
                throw new Exception("Product not found.");
            }
        }

        public List<Makeup> GetAllMakeupProducts(int pageNumber, int pageSize, string sortBy)
        {
            return products.OfType<Makeup>().Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();
        }

        public List<Product> GetAllProducts()
        {
            return products.ToList();
        }

        public List<Skincare> GetAllSkincareProducts(int pageNumber, int pageSize, string sortBy)
        {
            return products.OfType<Skincare>().Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();
        }

        public Product GetProductById(int productId)
        {
            return products.FirstOrDefault(p => p.Id == productId);
        }

        public void UpdateProduct(Product product)
        {
            var existingProduct = products.FirstOrDefault(p => p.Id == product.Id);
            if (existingProduct != null)
            {
                products.Remove(existingProduct);
                products.Add(product);
            }
            else
            {
                throw new Exception("Product not found.");
            }
        }

        public List<Product> GetMostSoldProducts()
        {
            return products.OrderByDescending(p => p.Quantity).Take(5).ToList();
        }

        public int GetTotalMakeupProductsCount()
        {
            return products.OfType<Makeup>().Count();
        }

        public int GetTotalSkincareProductsCount()
        {
            return products.OfType<Skincare>().Count();
        }

        public List<Product> GetAllProductsPaginated(int pageNumber, int pageSize)
        {
            return products.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();
        }

        public int GetTotalProductsCount()
        {
            return products.Count;
        }

        public Dictionary<int, int> GetCategoryPurchaseCountByUserId(int userId)
        {
            // Mock data for testing
            return new Dictionary<int, int> { { 1, 5 }, { 2, 3 } }; 
        }

        public List<Product> GetProductsByCategory(int categoryId, int limit)
        {
            return products.Where(p => p.Category.Id == categoryId).Take(limit).ToList();
        }
    }
}
