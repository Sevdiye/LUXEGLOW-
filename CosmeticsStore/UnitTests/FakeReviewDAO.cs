using System;
using System.Collections.Generic;
using System.Linq;
using Entity;

namespace UnitTests
{
    public class FakeReviewDAO
    {
        private readonly List<Review> _reviews;
        private readonly List<UserEntity> _users;
        private readonly List<Product> _products;
        private readonly List<Order> _orders;

        public FakeReviewDAO()
        {
            // Mock data for users, products, and orders
            _users = new List<UserEntity>
            {
                new UserEntity(1, "John", "Doe", "123456789", "john.doe@example.com", "hashedPass", new byte[32], "123 Main St", UserRole.Customer),
                new UserEntity(2, "Jane", "Smith", "987654321", "jane.smith@example.com", "hashedPass", new byte[32], "456 Main St", UserRole.Customer)
            };

            _products = new List<Product>
            {
                new Product(1, "Red Lipstick", 10.99m, "Matte lipstick", null, 100, "Makeup", null),
                new Product(2, "Nude Lipstick", 29.99m, "A moisturizing nude lipstick with a glossy finish", null, 50, "Makeup", null)
            };

            _orders = new List<Order>
            {
                new Order(1, _users[0], DateTime.Now, 100m, OrderStatus.Pending, "123 Main St", new List<OrderItem>()),
                new Order(2, _users[1], DateTime.Now, 50m, OrderStatus.Pending, "456 Main St", new List<OrderItem>())
            };

            // Mock data for reviews
            _reviews = new List<Review>
            {
                new Review(1, _users[0], _orders[0], _products[0], "Great product!", 5),
                new Review(2, _users[1], _orders[1], _products[1], "Very nice lipstick!", 4)
            };
        }

        public void AddReview(Review review)
        {
            _reviews.Add(review);
        }

        public void DeleteReview(int reviewId)
        {
            var review = _reviews.FirstOrDefault(r => r.Id == reviewId);
            if (review != null)
            {
                _reviews.Remove(review);
            }
        }

        public List<Review> GetReviewsByProduct(int productId)
        {
            return _reviews.Where(r => r.Product.Id == productId).ToList();
        }

        public List<Review> GetReviewsByUser(int userId)
        {
            return _reviews.Where(r => r.User.Id == userId).ToList();
        }

        public void UpdateReview(Review updatedReview)
        {
            var review = _reviews.FirstOrDefault(r => r.Id == updatedReview.Id);
            if (review != null)
            {
                var index = _reviews.IndexOf(review);
                _reviews[index] = updatedReview;
            }
        }

        public List<Review> GetAllReviews()
        {
            return _reviews;
        }
    }
}
