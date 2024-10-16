using System;
using System.Collections.Generic;
using DataAcceessLayer;
using DataAccessLayer;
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

        public List<Makeup> GetAllMakeupProducts()
        {
            return this.productDAO.GetAllMakeupProducts();
        }

        public List<Skincare> GetAllSkincareProducts()
        {
            return this.productDAO.GetAllSkincareProducts();
        }
    }
}
