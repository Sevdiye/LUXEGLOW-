using Entity;
using System;
using System.Collections.Generic;
using System.Linq;

public class FakeProductDAO
{
    private readonly List<Product> _products;
    private readonly List<Category> _categories;
    private readonly List<Order> _orders; 

    public FakeProductDAO()
    {
        // Mock data for categories
        _categories = new List<Category>
        {
            new Category(1, "Lipstick", "Makeup"),
            new Category(2, "Serum", "Skincare"),
        };

        _products = new List<Product>
        {
            new Makeup(1, "Red Lipstick", 10.99m, "Matte lipstick", _categories[0], 100, "Makeup", "Red", FinishType.Matte, Coverage.Full, null),
            new Makeup(2, "Nude Lipstick", 29.99m, "A moisturizing nude lipstick with a glossy finish", _categories[0], 50, "Makeup", "Beige", FinishType.Glossy, Coverage.Sheer, null),
            new Skincare(3, "Hydrate & Glow Moisturizer", 15.99m, "A deeply hydrating moisturizer for a radiant and refreshed look.", _categories[1], 30, "Skincare", SkinType.Dry, "Apply morning and night", null),
            new Skincare(4, "Sunscreen", 12.99m, "SPF 50 protection", _categories[1], 40, "Skincare", SkinType.Normal, "Apply before sun exposure", null),
            new Makeup(5, "Pink Lipstick", 19.99m, "A soft pink matte lipstick", _categories[0], 60, "Makeup", "Pink", FinishType.Matte, Coverage.Full, null),
    new Makeup(6, "Berry Lipstick", 21.99m, "A deep berry-colored matte lipstick", _categories[0], 40, "Makeup", "Berry", FinishType.Matte, Coverage.Full, null),
    new Skincare(7, "Anti-Aging Serum", 35.99m, "An anti-aging serum with retinol", _categories[1], 50, "Skincare", SkinType.Sensitive, "Apply nightly", null),
    new Skincare(8, "Vitamin C Serum", 28.99m, "A brightening serum with Vitamin C", _categories[1], 45, "Skincare", SkinType.Oily, "Apply morning and night", null),
     new Makeup(9, "Classic Red Lipstick", 12.99m, "A timeless red matte lipstick", _categories[0], 80, "Makeup", "Classic Red", FinishType.Matte, Coverage.Full, null),
    new Makeup(10, "Coral Lipstick", 17.99m, "A vibrant coral lipstick with a satin finish", _categories[0], 45, "Makeup", "Coral", FinishType.Satin, Coverage.Medium, null),
    new Skincare(11, "Cleansing Gel", 18.99m, "A gentle gel cleanser for all skin types", _categories[1], 100, "Skincare", SkinType.Normal, "Use daily for a clean face", null),
    new Skincare(12, "Firming Cream", 24.99m, "A firming cream for smoother skin", _categories[1], 70, "Skincare", SkinType.Oily, "Apply daily for firmer skin", null)

        };

        // Mock data for orders and order items
        _orders = new List<Order>
        {
            new Order(1, new UserEntity(1, "John", "Doe", "123456789", "john.doe@example.com", "hashedPass", new byte[32], "123 Main St", UserRole.Customer), DateTime.Now, 100m, OrderStatus.Pending, "123 Main St", new List<OrderItem>
            {
                new OrderItem(new Order(1, new UserEntity(1, "John", "Doe", "123456789", "john.doe@example.com", "hashedPass", new byte[32], "123 Main St", UserRole.Customer), DateTime.Now, 100m, OrderStatus.Pending, "123 Main St", new List<OrderItem>()), _products[0], 3), // Red Lipstick with quantity 3
                new OrderItem(new Order(1, new UserEntity(1, "John", "Doe", "123456789", "john.doe@example.com", "hashedPass", new byte[32], "123 Main St", UserRole.Customer), DateTime.Now, 100m, OrderStatus.Pending, "123 Main St", new List<OrderItem>()), _products[1], 5), // Nude Lipstick with quantity 5
            }),
            new Order(2, new UserEntity(2, "Jane", "Smith", "987654321", "jane.smith@example.com", "hashedPass", new byte[32], "456 Elm St", UserRole.Customer), DateTime.Now, 150m, OrderStatus.Delivered, "456 Elm St", new List<OrderItem>
            {
                new OrderItem(new Order(2, new UserEntity(2, "Jane", "Smith", "987654321", "jane.smith@example.com", "hashedPass", new byte[32], "456 Elm St", UserRole.Customer), DateTime.Now, 150m, OrderStatus.Delivered, "456 Elm St", new List<OrderItem>()), _products[2], 10)
            }),

        };
    }

        public void AddProduct(Product product)
        {
        _products.Add(product);
        }

    public void DeleteProduct(int productId)
    {
        var product = _products.FirstOrDefault(p => p.Id == productId);
        if (product != null)
        {
            _products.Remove(product);
        }
    }

    public List<Product> GetAllProducts()
    {
        return _products;
    }

    public List<Product> GetAllProductsPaginated(int pageNumber, int pageSize)
    {
        return _products
            .OrderBy(p => p.Name)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToList();
    }

    public List<Makeup> GetAllMakeupProducts(int pageNumber, int pageSize, string sortBy)
    {
        var makeupProducts = _products.OfType<Makeup>();

        // Apply sorting and pagination
        return ApplySorting(makeupProducts, sortBy)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Cast<Makeup>()
            .ToList();
    }

    public List<Skincare> GetAllSkincareProducts(int pageNumber, int pageSize, string sortBy)
    {
        var skincareProducts = _products.OfType<Skincare>();

        // Apply sorting and pagination
        return ApplySorting(skincareProducts, sortBy)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Cast<Skincare>()
            .ToList();
    }

    public Product GetProductById(int productId)
    {
        return _products.FirstOrDefault(p => p.Id == productId);
    }

    public void UpdateProduct(Product product)
    {
        var existingProduct = _products.FirstOrDefault(p => p.Id == product.Id);
        if (existingProduct != null)
        {
            var index = _products.IndexOf(existingProduct);
            _products[index] = product;
        }
    }

    // Statistics and Filtering
    public int GetTotalMakeupProductsCount()
    {
        return _products.Count(p => p is Makeup);
    }

    public int GetTotalSkincareProductsCount()
    {
        return _products.Count(p => p is Skincare);
    }

    public int GetTotalProductsCount()
    {
        return _products.Count;
    }

    public List<Product> GetMostSoldProducts()
    {
        // Create a dictionary to store productId and total sold quantity
        var productSales = new Dictionary<int, int>();

        // Aggregate sales quantities from OrderItems
        foreach (var order in _orders)
        {
            foreach (var orderItem in order.OrderItems)
            {
                if (productSales.ContainsKey(orderItem.Product.Id))
                {
                    productSales[orderItem.Product.Id] += orderItem.Quantity;
                }
                else
                {
                    productSales[orderItem.Product.Id] = orderItem.Quantity;
                }
            }
        }

        // Sort products by total sold quantity in descending order
        var mostSoldProducts = productSales
            .OrderByDescending(kvp => kvp.Value)
            .Take(8) // Get top 8
            .Select(kvp => _products.First(p => p.Id == kvp.Key)) // Find the product by ID
            .ToList();

        return mostSoldProducts;
    }


    public List<Product> GetProductsByCategory(int categoryId, int limit)
    {
        return _products
            .Where(p => p.Category.Id == categoryId)
            .Take(limit)
            .ToList();
    }

    // Helper function for sorting
    private IEnumerable<Product> ApplySorting(IEnumerable<Product> products, string sortBy)
    {
        return sortBy switch
        {
            "NameAsc" => products.OrderBy(p => p.Name),
            "NameDesc" => products.OrderByDescending(p => p.Name),
            "PriceAsc" => products.OrderBy(p => p.Price),
            "PriceDesc" => products.OrderByDescending(p => p.Price),
            _ => products.OrderBy(p => p.Name),
        };
    }
    public Dictionary<int, int> GetCategoryPurchaseCountByUserId(int userId)
    {
        // Mock data simulating purchase counts
        return new Dictionary<int, int>
        {
            { 1, 5 }, // CategoryId 1 (Makeup) - 5 purchases
            { 2, 3 }, // CategoryId 2 (Skincare) - 3 purchases
        };
    }
}
//// Dictionary to track the total quantity sold for each product
//var productSales = new Dictionary<int, int>();

//// Iterate through orders and order items to aggregate sales
//foreach (var order in _orders)
//{
//    foreach (var orderItem in order.OrderItems)
//    {
//        var productId = orderItem.Product.Id;
//        var quantity = orderItem.Quantity;

//        // Update the total quantity sold for the product
//        if (productSales.ContainsKey(productId))
//        {
//            productSales[productId] += quantity;
//        }
//        else
//        {
//            productSales[productId] = quantity;
//        }
//    }
//}

//// Sort products by total quantity sold in descending order
//var mostSoldProductIds = productSales
//    .OrderByDescending(kv => kv.Value) // Sort by quantity sold
//    .Take(8) // Take the top 8 products
//    .Select(kv => kv.Key) // Get the product IDs
//    .ToList();

//// Retrieve the corresponding product objects from the _products list
//var mostSoldProducts = _products
//    .Where(p => mostSoldProductIds.Contains(p.Id))
//    .OrderByDescending(p => productSales[p.Id]) // Ensure correct order based on sales
//    .ToList();

//return mostSoldProducts;
//    }