using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Entity;

namespace DataAcceessLayer
{
    public class ReviewDAO : DatabaseConnection, IReviewDAO
    {
        public void AddReview(Review review)
        {
            string query = "INSERT INTO Review (fk_user_id, fk_order_id, fk_product_id, description, stars) VALUES (@UserId, @OrderId, @ProductId, @Description, @Stars)";
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserId", review.User.Id);
                        command.Parameters.AddWithValue("@OrderId", review.Order.Id);
                        command.Parameters.AddWithValue("@ProductId", review.Product.Id);
                        command.Parameters.AddWithValue("@Description", review.Description);
                        command.Parameters.AddWithValue("@Stars", review.Stars);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error while adding a new review to the database.", ex);
            }
        }

        public List<Review> GetReviewsByProduct(int productId)
        {
            string query = @"
        SELECT r.id, r.description, r.stars, u.id, u.first_name, u.last_name, o.id, p.id, p.name 
        FROM Review r
        JOIN [User] u ON r.fk_user_id = u.id
        JOIN [Order] o ON r.fk_order_id = o.id
        JOIN Product p ON r.fk_product_id = p.id
        WHERE p.id = @ProductId";

            List<Review> reviews = new List<Review>();

            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ProductId", productId);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                // Construct objects
                                var user = new UserEntity(
                                    reader.GetInt32(3),
                                    reader.GetString(4),  // first_name
                                    reader.GetString(5),  // last_name
                                    null,
                                    null,
                                    null,
                                    null,
                                    null,
                                    UserRole.Customer
                                );

                                var order = new Order(
                                    reader.GetInt32(6),
                                    user,
                                    DateTime.Now,
                                    0,
                                    OrderStatus.Delivered,
                                    null,
                                    new List<OrderItem>()
                                );

                                var product = new Product(
                                    reader.GetInt32(7),
                                    reader.GetString(8),  // name
                                    0,
                                    null,
                                    null,
                                    0,
                                    null,
                                    null
                                );

                                var review = new Review(
                                    reader.GetInt32(0),
                                    user,
                                    order,
                                    product,
                                    reader.GetString(1),  // description
                                    reader.GetInt32(2)  // stars
                                );

                                reviews.Add(review);
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error while retrieving reviews from the database.", ex);
            }

            return reviews;
        }


        public List<Review> GetReviewsByUser(int userId)
        {
            string query = @"
                SELECT r.id, r.description, r.stars, u.id, u.first_name, u.last_name, o.id, p.id, p.name 
                FROM Review r
                JOIN [User] u ON r.fk_user_id = u.id
                JOIN [Order] o ON r.fk_order_id = o.id
                JOIN Product p ON r.fk_product_id = p.id
                WHERE u.id = @UserId";

            List<Review> reviews = new List<Review>();

            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserId", userId);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var user = new UserEntity(reader.GetInt32(3), reader.GetString(4), reader.GetString(5), null, null, null, null, null, UserRole.Customer);
                                var order = new Order(reader.GetInt32(6), user, DateTime.Now, 0, OrderStatus.Delivered, null, new List<OrderItem>());
                                var product = new Product(reader.GetInt32(7), reader.GetString(8), 0, null, null, 0, null, null);

                                var review = new Review(reader.GetInt32(0), user, order, product, reader.GetString(1), reader.GetInt32(2));
                                reviews.Add(review);
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error while retrieving reviews from the database.", ex);
            }

            return reviews;
        }

        public void UpdateReview(Review review)
        {
            string query = "UPDATE Review SET description = @Description, stars = @Stars WHERE id = @ReviewId";

            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Description", review.Description);
                        command.Parameters.AddWithValue("@Stars", review.Stars);
                        command.Parameters.AddWithValue("@ReviewId", review.Id);

                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error while updating the review in the database.", ex);
            }
        }

        public void DeleteReview(int reviewId)
        {
            string query = "DELETE FROM Review WHERE id = @ReviewId";

            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ReviewId", reviewId);

                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error while deleting the review from the database.", ex);
            }
        }
        public List<Review> GetAllReviews()
        {
            string query = @"
        SELECT r.id, r.description, r.stars, u.id, u.first_name, u.last_name, o.id, p.id, p.name 
        FROM Review r
        JOIN [User] u ON r.fk_user_id = u.id
        JOIN [Order] o ON r.fk_order_id = o.id
        JOIN Product p ON r.fk_product_id = p.id";

            List<Review> reviews = new List<Review>();

            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var user = new UserEntity(
                                    reader.GetInt32(3),
                                    reader.GetString(4),  // first_name
                                    reader.GetString(5),  // last_name
                                    null,
                                    null,
                                    null,
                                    null,
                                    null,
                                    UserRole.Customer
                                );

                                var order = new Order(
                                    reader.GetInt32(6),
                                    user,
                                    DateTime.Now,
                                    0,
                                    OrderStatus.Delivered,
                                    null,
                                    new List<OrderItem>()
                                );

                                var product = new Product(
                                    reader.GetInt32(7),
                                    reader.GetString(8),  // name
                                    0,
                                    null,
                                    null,
                                    0,
                                    null,
                                    null
                                );

                                var review = new Review(
                                    reader.GetInt32(0),
                                    user,
                                    order,
                                    product,
                                    reader.GetString(1),  // description
                                    reader.GetInt32(2)  // stars
                                );

                                reviews.Add(review);
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error while retrieving all reviews from the database.", ex);
            }

            return reviews;
        }



    }
}
