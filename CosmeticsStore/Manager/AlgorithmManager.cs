using System;
using System.Collections.Generic;
using System.Linq;
using DataAcceessLayer;
using Entity;

namespace Manager
{
    public class AlgorithmManager
    {
        private readonly IOrderDAO _orderDAO;
        private readonly IProductDAO _productDAO;

        public AlgorithmManager(IOrderDAO orderDAO, IProductDAO productDAO)
        {
            _orderDAO = orderDAO;
            _productDAO = productDAO;
            
        }
  
        public List<Product> GetMostPurchasedProducts()
        {
            try
            {
                return _productDAO.GetMostSoldProducts();
            }
            catch (Exception ex)
            {
                throw new Exception("Error while retrieving most purchased products.", ex);
            }
        }

        public List<Product> GetRecommendedProducts(int userId)
        {
            List<Product> recommendedProducts = new List<Product>();

            try
            {
                int orderCount = _orderDAO.GetOrderCountByUserId(userId); 

                // get category purchase counts for the user
                Dictionary<int, int> categoryCounts = _productDAO.GetCategoryPurchaseCountByUserId(userId);

                if (categoryCounts.Count == 0)
                {
                    return _productDAO.GetMostSoldProducts();
                }

                // sort categories by purchase count
                List<KeyValuePair<int, int>> sortedCategories = categoryCounts.OrderByDescending(c => c.Value).ToList();

                // products from the most-ordered category
                int mostOrderedCategoryId = sortedCategories[0].Key;
                List<Product> mostOrderedProducts = _productDAO.GetProductsByCategory(mostOrderedCategoryId, 5);
                recommendedProducts.AddRange(mostOrderedProducts);

                if (orderCount <= 3)
                {
                    // less than 4 orders
                    IEnumerable<Product> popularProducts = _productDAO.GetMostSoldProducts().Take(3);
                    recommendedProducts.AddRange(popularProducts);
                }
                else
                {
                    if (categoryCounts.Count > 1 && sortedCategories.Count > 1)
                    {
                        // products from the second most-ordered category
                        int secondMostOrderedCategoryId = sortedCategories[1].Key;
                        List<Product> secondOrderedProducts = _productDAO.GetProductsByCategory(secondMostOrderedCategoryId, 3);
                        recommendedProducts.AddRange(secondOrderedProducts);
                    }
                    else
                    {
                        IEnumerable<Product> popularProducts = _productDAO.GetMostSoldProducts().Take(3);
                        recommendedProducts.AddRange(popularProducts);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error while generating product recommendations.", ex);
            }

            return recommendedProducts;
        }
    }
}


