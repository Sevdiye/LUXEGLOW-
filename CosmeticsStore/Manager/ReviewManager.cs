using System;
using System.Collections.Generic;
using DataAcceessLayer;
using Entity;

namespace Manager
{
    public class ReviewManager
    {
        private readonly IReviewDAO _reviewDAO;

        public ReviewManager(IReviewDAO reviewDAO)
        {
            _reviewDAO = reviewDAO;
        }

        public void AddReview(Review review)
        {
            if (review == null)
            {
                throw new ArgumentNullException(nameof(review), "Review cannot be null.");
            }

            if (review.Stars < 1 || review.Stars > 5)
            {
                throw new ArgumentException("Stars must be between 1 and 5.");
            }

            _reviewDAO.AddReview(review);
        }

        public List<Review> GetReviewsByProduct(int productId)
        {
            if (productId <= 0)
            {
                throw new ArgumentException("Product ID must be greater than zero.");
            }

            return _reviewDAO.GetReviewsByProduct(productId);
        }

        public List<Review> GetReviewsByUser(int userId)
        {
            if (userId <= 0)
            {
                throw new ArgumentException("User ID must be greater than zero.");
            }

            return _reviewDAO.GetReviewsByUser(userId);
        }

        public void UpdateReview(Review review)
        {
            if (review == null)
            {
                throw new ArgumentNullException(nameof(review), "Review cannot be null.");
            }

            if (review.Stars < 1 || review.Stars > 5)
            {
                throw new ArgumentException("Stars must be between 1 and 5.");
            }

            _reviewDAO.UpdateReview(review);
        }

        public void DeleteReview(int reviewId)
        {
            if (reviewId <= 0)
            {
                throw new ArgumentException("Review ID must be greater than zero.");
            }

            _reviewDAO.DeleteReview(reviewId);
        }
        public List<Review> GetAllReviews()
        {
            return _reviewDAO.GetAllReviews();
        }
    }
}
