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

        // Get the 8 most sold products overall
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
            var recommendedProducts = new List<Product>();

            try
            {
                // Get the user's order count (total number of orders)
                var orderCount = _orderDAO.GetOrderCountByUserId(userId); // Assume you have a method to fetch the total number of orders by the user.

                // Get category purchase counts for the user
                var categoryCounts = _productDAO.GetCategoryPurchaseCountByUserId(userId);

                if (categoryCounts.Count == 0)
                {
                    // If no order history, return most popular products
                    return _productDAO.GetMostSoldProducts();
                }

                // Sort categories by purchase count
                var sortedCategories = categoryCounts.OrderByDescending(c => c.Value).ToList();

                // Fetch products from the most-ordered category
                var mostOrderedCategoryId = sortedCategories[0].Key;
                var mostOrderedProducts = _productDAO.GetProductsByCategory(mostOrderedCategoryId, 5);
                recommendedProducts.AddRange(mostOrderedProducts);

                if (orderCount < 3)
                {
                    // If less than 3 orders, fetch the most popular products
                    var popularProducts = _productDAO.GetMostSoldProducts().Take(3);
                    recommendedProducts.AddRange(popularProducts);
                }
                else
                {
                    if (categoryCounts.Count > 1 && sortedCategories.Count > 1)
                    {
                        // Fetch products from the second most-ordered category
                        var secondMostOrderedCategoryId = sortedCategories[1].Key;
                        var secondOrderedProducts = _productDAO.GetProductsByCategory(secondMostOrderedCategoryId, 3);
                        recommendedProducts.AddRange(secondOrderedProducts);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error while generating product recommendations.", ex);
            }

            return recommendedProducts;
        }


        //// Get personalized product recommendations for a user
        //public List<Product> GetUserRecommendations(int userId)
        //{
        //    try
        //    {
        //        var orderHistory = _orderDAO.GetOrdersByUserId(userId);
        //        var recommendationList = new List<Product>();

        //        if (orderHistory.Count == 0)
        //        {
        //            // No orders: display 8 most purchased products
        //            recommendationList = GetMostPurchasedProducts(); // Using the updated method
        //        }
        //        else if (orderHistory.Count < 3)
        //        {
        //            // Less than 3 orders: display 5 products from the user's most ordered category and 3 of the most popular products
        //            var mostOrderedCategory = GetUserMostOrderedCategory(userId);

        //            if (string.IsNullOrEmpty(mostOrderedCategory))
        //            {
        //                // If the category is empty, just return the most popular products
        //                recommendationList = GetMostPurchasedProducts();
        //            }
        //            else
        //            {
        //                var categoryProducts = _productDAO.GetProductsByCategory(mostOrderedCategory, 5); // Take 5 products from the category
        //                var topProducts = GetMostPurchasedProducts().Take(3).ToList(); // Take 3 of the most popular products

        //                recommendationList.AddRange(categoryProducts);
        //                recommendationList.AddRange(topProducts);
        //            }
        //        }
        //        else
        //        {
        //            // More than 3 orders: display 5 products from the user's most ordered category and 3 from the second most ordered category
        //            var topCategories = GetUserTopCategories(userId);
        //            var category1 = topCategories.Keys.ElementAtOrDefault(0); // First most ordered category
        //            var category2 = topCategories.Keys.ElementAtOrDefault(1); // Second most ordered category

        //            var categoryProducts1 = _productDAO.GetProductsByCategory(category1, 5); // Take 5 products from the first category
        //            var categoryProducts2 = category2 != null ? _productDAO.GetProductsByCategory(category2, 3) : new List<Product>(); // Take 3 products from the second category

        //            recommendationList.AddRange(categoryProducts1);
        //            recommendationList.AddRange(categoryProducts2);
        //        }

        //        // Ensure the list always returns at least 8 recommendations
        //        if (recommendationList.Count < 8)
        //        {
        //            var remainingProducts = GetMostPurchasedProducts().Take(8 - recommendationList.Count).ToList();
        //            recommendationList.AddRange(remainingProducts);
        //        }

        //        return recommendationList;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception("Error while retrieving user recommendations.", ex);
        //    }
        //}

        //// Get the user's most ordered category
        //private string GetUserMostOrderedCategory(int userId)
        //{
        //    var orderHistory = _orderDAO.GetOrdersByUserId(userId);
        //    var categoryCount = new Dictionary<string, int>();

        //    foreach (var order in orderHistory)
        //    {
        //        foreach (var item in order.OrderItems)
        //        {
        //            // Check if the Product and Category are not null before accessing Category.Name
        //            if (item.Product != null && item.Product.Category != null)
        //            {
        //                string category = item.Product.Category.Name;
        //                if (!string.IsNullOrEmpty(category)) // Ensure the category is not empty
        //                {
        //                    if (categoryCount.ContainsKey(category))
        //                    {
        //                        categoryCount[category]++;
        //                    }
        //                    else
        //                    {
        //                        categoryCount[category] = 1;
        //                    }
        //                }
        //            }
        //        }
        //    }

        //    // If no categories were found or counted, throw an exception or return a valid fallback category name
        //    if (categoryCount.Count == 0)
        //    {
        //        throw new ArgumentException($"No categories found in orders for user {userId}", nameof(userId));
        //    }

        //    // Return the most ordered category, or use a default category if there's a problem
        //    var mostOrderedCategory = categoryCount.OrderByDescending(x => x.Value).FirstOrDefault().Key;

        //    if (string.IsNullOrEmpty(mostOrderedCategory))
        //    {
        //        // Handle edge case where the category is empty after counting
        //        throw new ArgumentException($"Most ordered category is empty for user {userId}");
        //    }

        //    return mostOrderedCategory;
        //}



        //// Get the user's most ordered and second most ordered categories
        //private Dictionary<string, int> GetUserTopCategories(int userId)
        //{
        //    var orderHistory = _orderDAO.GetOrdersByUserId(userId);
        //    var categoryCount = new Dictionary<string, int>();

        //    foreach (var order in orderHistory)
        //    {
        //        foreach (var item in order.OrderItems)
        //        {
        //            // Check if the product has a category before accessing its Name
        //            if (item.Product.Category != null)
        //            {
        //                string category = item.Product.Category.Name;
        //                if (categoryCount.ContainsKey(category))
        //                {
        //                    categoryCount[category]++;
        //                }
        //                else
        //                {
        //                    categoryCount[category] = 1;
        //                }
        //            }
        //        }
        //    }

        //    // Sort categories by count in descending order and take the top 2
        //    var topCategories = categoryCount.OrderByDescending(x => x.Value).Take(2).ToDictionary(x => x.Key, x => x.Value);

        //    return topCategories;
        // }

    }

}

