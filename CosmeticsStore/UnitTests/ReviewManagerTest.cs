using System;
using System.Collections.Generic;
using Entity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Manager;
using UnitTests;

namespace UnitTests
{
    [TestClass]
    public class ReviewManagerTest
    {
        private ReviewManager reviewManager;
        private FakeReviewDAO fakeReviewDAO;

        [TestInitialize]
        public void Setup()
        {
            fakeReviewDAO = new FakeReviewDAO();
            reviewManager = new ReviewManager(fakeReviewDAO);
        }

        [TestMethod]
        public void AddReview_ValidReview_ShouldAddReview()
        {
            // Arrange
            UserEntity user = new UserEntity(1, "John", "Doe", "123456789", "john.doe@outlook.com", "hashedPass", new byte[32], "123 Main St", UserRole.Customer);
            Product product = new Product(1, "Red Lipstick", 10.99m, "Matte lipstick", null, 100, "Makeup", null);
            Order order = new Order(1, user, DateTime.Now, 100m, OrderStatus.Pending, "123 Main St", new List<OrderItem>());
            Review newReview = new Review(3, user, order, product, "Amazing product!", 5);

            // Act
            reviewManager.AddReview(newReview);

            // Assert
            var reviews = reviewManager.GetAllReviews();
            Assert.AreEqual(3, reviews.Count);
            Assert.AreEqual("Amazing product!", reviews[2].Description);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void AddReview_NullReview_ShouldThrowException()
        {
            // Act
            reviewManager.AddReview(null);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void AddReview_InvalidStars_ShouldThrowException()
        {
            // Arrange
            UserEntity user = new UserEntity(1, "John", "Doe", "123456789", "john.doe@outlook.com", "hashedPass", new byte[32], "123 Main St", UserRole.Customer);
            Product product = new Product(1, "Red Lipstick", 10.99m, "Matte lipstick", null, 100, "Makeup", null);
            Order order = new Order(1, user, DateTime.Now, 100m, OrderStatus.Pending, "123 Main St", new List<OrderItem>());
            Review invalidReview = new Review(4, user, order, product, "Bad product!", 6);

            // Act
            reviewManager.AddReview(invalidReview);
        }

        [TestMethod]
        public void GetReviewsByProduct_ValidProductId_ShouldReturnReviews()
        {
            // Act
            List<Review> reviews = reviewManager.GetReviewsByProduct(1);

            // Assert
            Assert.AreEqual(1, reviews.Count);
            Assert.AreEqual("Great product!", reviews[0].Description);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void GetReviewsByProduct_InvalidProductId_ShouldThrowException()
        {
            // Act
            reviewManager.GetReviewsByProduct(0);
        }

        [TestMethod]
        public void GetReviewsByUser_ValidUserId_ShouldReturnReviews()
        {
            // Act
            List<Review> reviews = reviewManager.GetReviewsByUser(1);

            // Assert
            Assert.AreEqual(1, reviews.Count);
            Assert.AreEqual("Great product!", reviews[0].Description);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void GetReviewsByUser_InvalidUserId_ShouldThrowException()
        {
            // Act
            reviewManager.GetReviewsByUser(0);
        }

        [TestMethod]
        public void UpdateReview_ValidReview_ShouldUpdateReview()
        {
            // Arrange
            Review updatedReview = new Review(1, fakeReviewDAO.GetReviewsByUser(1)[0].User, null, null, "Updated description!", 5);

            // Act
            reviewManager.UpdateReview(updatedReview);

            // Assert
            var review = fakeReviewDAO.GetReviewsByUser(1)[0];
            Assert.AreEqual("Updated description!", review.Description);
            Assert.AreEqual(5, review.Stars);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void UpdateReview_NullReview_ShouldThrowException()
        {
            // Act
            reviewManager.UpdateReview(null);
        }

        [TestMethod]
        public void DeleteReview_ValidReviewId_ShouldRemoveReview()
        {
            // Arrange
            int reviewId = 1;

            // Act
            reviewManager.DeleteReview(reviewId);

            // Assert
            var reviews = fakeReviewDAO.GetAllReviews();
            Assert.AreEqual(1, reviews.Count);
            Assert.IsNull(reviews.FirstOrDefault(r => r.Id == reviewId));
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void DeleteReview_InvalidReviewId_ShouldThrowException()
        {
            // Act
            reviewManager.DeleteReview(0);
        }

        [TestMethod]
        public void GetAllReviews_ShouldReturnAllReviews()
        {
            // Act
            List<Review> reviews = reviewManager.GetAllReviews();

            // Assert
            Assert.AreEqual(2, reviews.Count);
        }
    }
}
