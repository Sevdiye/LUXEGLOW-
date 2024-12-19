using System;
using System.Collections.Generic;
using System.Linq;
using Entity;

namespace Manager
{
    public class AlgorithmManager
    {
        private readonly OrderManager _orderManager;
        private readonly ProductManager _productManager;

        public AlgorithmManager(OrderManager orderManager, ProductManager productManager)
        {
            _orderManager = orderManager;
            _productManager = productManager;
        }

        public List<Product> GetRecommendedProducts(int userId)
        {
            // Step 1: Retrieve user's purchase history
            List<Order> orders = _orderManager.GetOrdersByUserId(userId);

            if (orders == null || orders.Count == 0)
            {
                // Step 2: No purchase history, recommend top 5 popular products
                return GetTopSellingProducts(5);
            }

            // Step 3: Analyze purchase history
            Dictionary<string, int> productCounts = new Dictionary<string, int>(); // Category -> Count
            List<decimal> priceRanges = new List<decimal>();

            foreach (Order order in orders)
            {
                foreach (OrderItem item in order.OrderItems)
                {
                    // Track category frequency
                    string category = item.Product.Category.Name;
                    if (productCounts.ContainsKey(category))
                    {
                        productCounts[category]++;
                    }
                    else
                    {
                        productCounts[category] = 1;
                    }

                    // Track price range
                    priceRanges.Add(item.Product.Price);
                }
            }

            // Step 4: Identify most purchased and second-most purchased categories
            List<string> sortedCategories = productCounts
                .OrderByDescending(c => c.Value)
                .Take(2)
                .Select(c => c.Key)
                .ToList();

            // Step 5: Calculate average price range
            decimal avgPrice = priceRanges.Average();

            // Step 6: Fetch products from the most purchased category
            List<Product> recommendedProducts = new List<Product>();
            if (sortedCategories.Count > 0)
            {
                string mostPurchasedCategory = sortedCategories[0];
                recommendedProducts.AddRange(GetProductsByCategoryAndPrice(mostPurchasedCategory, avgPrice, 5));
            }

            // Step 7: Fetch products from the second-most purchased category
            if (sortedCategories.Count > 1)
            {
                string secondPurchasedCategory = sortedCategories[1];
                recommendedProducts.AddRange(GetProductsByCategoryAndPrice(secondPurchasedCategory, avgPrice, 3));
            }

            return recommendedProducts;
        }

        private List<Product> GetTopSellingProducts(int count)
        {
            List<Product> allProducts = _productManager.GetAllProducts();

            return allProducts
                .OrderByDescending(p => p.Quantity) 
                .Take(count)
                .ToList();
        }

        private List<Product> GetProductsByCategoryAndPrice(string categoryName, decimal targetPrice, int count)
        {
            List<Product> allProducts = _productManager.GetAllProducts();

            return allProducts
                .Where(p => p.Category.Name == categoryName && Math.Abs(p.Price - targetPrice) <= 10) 
                .Take(count)
                .ToList();
        }
    }
}
