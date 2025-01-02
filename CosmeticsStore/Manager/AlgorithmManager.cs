using System;
using System.Collections.Generic;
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

        // Get the 8 most sold products overall using the new method
        public List<Product> GetMostPurchasedProducts()
        {
            try
            {
                // Call the new GetMostSoldProducts method from the product DAO
                return _productDAO.GetMostSoldProducts(); // Using the new method
            }
            catch (Exception ex)
            {
                throw new Exception("Error while retrieving most purchased products.", ex);
            }
        }

        // Get personalized product recommendations for a user
        public List<Product> GetUserRecommendations(int userId)
        {
            try
            {
                var orderHistory = _orderDAO.GetOrdersByUserId(userId);
                var recommendationList = new List<Product>();

                if (orderHistory.Count == 0)
                {
                    // No orders: display 8 most purchased products
                    recommendationList = GetMostPurchasedProducts(); // Using the updated method
                }
                else if (orderHistory.Count < 3)
                {
                    // Less than 3 orders: display 5 products from the user's most ordered category and 3 of the most popular products
                    var mostOrderedCategory = GetUserMostOrderedCategory(userId);
                    var categoryProducts = _productDAO.GetProductsByCategory(mostOrderedCategory).Take(5).ToList();
                    var topProducts = GetMostPurchasedProducts().Take(3).ToList(); // Updated method usage

                    recommendationList.AddRange(categoryProducts);
                    recommendationList.AddRange(topProducts);
                }
                else
                {
                    // More than 3 orders: display 5 products from the user's most ordered category and 3 from the second most ordered category
                    var topCategories = GetUserTopCategories(userId);

                    // Get the top two categories (keys from the dictionary)
                    var category1 = topCategories.Keys.ElementAtOrDefault(0);  // First most ordered category
                    var category2 = topCategories.Keys.ElementAtOrDefault(1);  // Second most ordered category

                    // If there are no second category, use the first category again
                    var categoryProducts1 = _productDAO.GetProductsByCategory(category1).Take(5).ToList();
                    var categoryProducts2 = category2 != null ? _productDAO.GetProductsByCategory(category2).Take(3).ToList() : new List<Product>();

                    recommendationList.AddRange(categoryProducts1);
                    recommendationList.AddRange(categoryProducts2);
                }

                return recommendationList;
            }
            catch (Exception ex)
            {
                throw new Exception("Error while retrieving user recommendations.", ex);
            }
        }

        // Get the user's most ordered category
        private string GetUserMostOrderedCategory(int userId)
        {
            var orderHistory = _orderDAO.GetOrdersByUserId(userId);
            var categoryCount = new Dictionary<string, int>();

            foreach (var order in orderHistory)
            {
                foreach (var item in order.OrderItems)
                {
                    // Check if the Product and Category are not null before accessing Category.Name
                    if (item.Product != null && item.Product.Category != null)
                    {
                        string category = item.Product.Category.Name;
                        if (!string.IsNullOrEmpty(category)) // Ensure the category is not empty
                        {
                            if (categoryCount.ContainsKey(category))
                            {
                                categoryCount[category]++;
                            }
                            else
                            {
                                categoryCount[category] = 1;
                            }
                        }
                    }
                }
            }

            // Handle case where no category was found
            return categoryCount.OrderByDescending(x => x.Value).FirstOrDefault().Key ?? "DefaultCategory";
        }



        // Get the user's most ordered and second most ordered categories
        private Dictionary<string, int> GetUserTopCategories(int userId)
        {
            var orderHistory = _orderDAO.GetOrdersByUserId(userId);
            var categoryCount = new Dictionary<string, int>();

            foreach (var order in orderHistory)
            {
                foreach (var item in order.OrderItems)
                {
                    string category = item.Product.Category.Name;
                    if (categoryCount.ContainsKey(category))
                    {
                        categoryCount[category]++;
                    }
                    else
                    {
                        categoryCount[category] = 1;
                    }
                }
            }

            // Sort categories by count in descending order and take the top 2
            var topCategories = categoryCount.OrderByDescending(x => x.Value).Take(2).ToDictionary(x => x.Key, x => x.Value);

            return topCategories;
        }

    }
}
