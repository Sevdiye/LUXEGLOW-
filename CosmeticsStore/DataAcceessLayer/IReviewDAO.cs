using Entity;

namespace DataAcceessLayer
{
    public interface IReviewDAO
    {
        void AddReview(Review review);
        List<Review> GetReviewsByProduct(int productId);
        List<Review> GetReviewsByUser(int userId);
        void UpdateReview(Review review);
        void DeleteReview(int reviewId);
        List<Review> GetAllReviews();
    }
}