using System;
using System.Collections.Generic;
using DataAcceessLayer;
using Entity;

namespace Manager
{
    public class ProductManager
    {
        private IProductDAO productDAO;

        public ProductManager(IProductDAO product)
        {
            this.productDAO = product;
        }
        public void AddProduct(Product product)
        {
            this.productDAO.AddProduct(product);
        }
        public void UpdateProduct(Product product)
        {
            this.productDAO.UpdateProduct(product);
        }

        public void DeleteProduct(int productId)
        {
            this.productDAO.DeleteProduct(productId);
        }
        public Product GetProductById(int productId)
        {
            return this.productDAO.GetProductById(productId);
        }

        public List<Product> GetAllProducts()
        {
            return this.productDAO.GetAllProducts();
        }
        public List<Makeup> GetAllMakeupProducts(int pageNumber, int pageSize, string sortBy)
        {
            return this.productDAO.GetAllMakeupProducts(pageNumber, pageSize, sortBy);
        }

        public List<Skincare> GetAllSkincareProducts(int pageNumber, int pageSize, string sortBy)
        {
            return this.productDAO.GetAllSkincareProducts(pageNumber, pageSize, sortBy);
        }
        public int GetTotalMakeupProductsCount()
        {
            return this.productDAO.GetTotalMakeupProductsCount();
        }
        public int GetTotaSkincareProductsCount()
        {
            return this.productDAO.GetTotalSkincareProductsCount();
        }
        public List<Product> GetAllProductsPaginated(int pageNumber, int pageSize)
        {
            return this.productDAO.GetAllProductsPaginated(pageNumber, pageSize);
        }
        public int GetTotalProductsCount()
        {
            return this.productDAO.GetTotalProductsCount();
        }
        public List<Makeup> GetAllMakeupProductsWithoutPagination(string sortBy) 
        {
            return this.productDAO.GetAllMakeupProductsWithoutPagination(sortBy);
        }
        public List<Product> GetMostSoldProducts()
        {
            return this.productDAO.GetMostSoldProducts();  
        }
    }
}
