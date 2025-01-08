using System;
using System.Collections.Generic;
using System.Linq;
using DataAcceessLayer;
using Entity;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTests
{
    [TestClass]
    public class ReviewDAOTest
    {
        private FakeReviewDAO fakeReviewDAO;

        [TestInitialize]
        public void Setup()
        {
            fakeReviewDAO = new FakeReviewDAO();
        }

        [TestMethod]
        public void AddReview_ShouldAddReviewToDAO()
        {
            // Arrange
            var user = new UserEntity(1, "John", "Doe", "123456789", "john.doe@example.com", "hashedPass", new byte[32], "123 Main St", UserRole.Customer);
            var product = new Product(1, "Red Lipstick", 10.99m, "Matte lipstick", null, 100, "Makeup", null);
            var order = new Order(1, user, DateTime.Now, 100m, OrderStatus.Pending, "123 Main St", new List<OrderItem>());

            var newReview = new Review(3, user, order, product, "Excellent product!", 5);

            // Act
            fakeReviewDAO.AddReview(newReview);

            // Assert
            var reviews = fakeReviewDAO.GetAllReviews();
            Assert.AreEqual(3, reviews.Count); // Check if review count increased
            Assert.AreEqual("Excellent product!", reviews.Last().Description); // Check if the new review is added
        }

        [TestMethod]
        public void DeleteReview_ShouldRemoveReviewFromDAO()
        {
            // Arrange
            var reviewId = 1;

            // Act
            fakeReviewDAO.DeleteReview(reviewId);

            // Assert
            var reviews = fakeReviewDAO.GetAllReviews();
            Assert.AreEqual(1, reviews.Count); // Check if one review was deleted
            Assert.IsNull(fakeReviewDAO.GetReviewsByProduct(1).FirstOrDefault(r => r.Id == reviewId)); // Check if the review is removed
        }

        [TestMethod]
        public void UpdateReview_ShouldUpdateReviewInDAO()
        {
            // Arrange
            var user = new UserEntity(2, "Jane", "Smith", "987654321", "jane.smith@example.com", "hashedPass", new byte[32], "456 Main St", UserRole.Customer);
            var product = new Product(2, "Nude Lipstick", 29.99m, "A moisturizing nude lipstick", null, 50, "Makeup", null);
            var order = new Order(2, user, DateTime.Now, 50m, OrderStatus.Pending, "456 Main St", new List<OrderItem>());

            var updatedReview = new Review(2, user, order, product, "Amazing lipstick!", 5);

            // Act
            fakeReviewDAO.UpdateReview(updatedReview);

            // Assert
            var review = fakeReviewDAO.GetReviewsByProduct(2).FirstOrDefault(r => r.Id == 2);
            Assert.IsNotNull(review);
            Assert.AreEqual("Amazing lipstick!", review.Description); // Check updated review description
            Assert.AreEqual(5, review.Stars); // Check updated stars
        }

        [TestMethod]
        public void GetReviewsByProduct_ShouldReturnCorrectReviews()
        {
            // Act
            var reviews = fakeReviewDAO.GetReviewsByProduct(1);

            // Assert
            Assert.AreEqual(1, reviews.Count); // Ensure only 1 review for product 1
            Assert.AreEqual("Great product!", reviews.First().Description); // Ensure review description is correct
        }

        [TestMethod]
        public void GetReviewsByUser_ShouldReturnCorrectReviews()
        {
            // Act
            var reviews = fakeReviewDAO.GetReviewsByUser(1);

            // Assert
            Assert.AreEqual(1, reviews.Count); // Ensure only 1 review by user 1
            Assert.AreEqual("Great product!", reviews.First().Description); // Ensure review description is correct
        }

        [TestMethod]
        public void GetAllReviews_ShouldReturnAllReviews()
        {
            // Act
            var reviews = fakeReviewDAO.GetAllReviews();

            // Assert
            Assert.AreEqual(2, reviews.Count); // Ensure there are 2 reviews
        }
    }
}
