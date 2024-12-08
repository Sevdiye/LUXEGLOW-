using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Entity;

namespace DataAcceessLayer
{
    public class OrderDAO : DatabaseConnection, IOrderDAO
    {
        public void AddOrder(Order order)
        {
            string query = "INSERT INTO [Order] (fk_user_id, order_date, status, total_price, address) " +
                           "VALUES (@UserId, @OrderDate, @Status, @TotalPrice, @Address)";

            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserId", order.User.Id);
                        command.Parameters.AddWithValue("@OrderDate", order.OrderDate);
                        command.Parameters.AddWithValue("@Status", order.Status.ToString());
                        command.Parameters.AddWithValue("@TotalPrice", order.TotalAmount);
                        command.Parameters.AddWithValue("@Address", order.User.Address);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error while adding an order to the database.", ex);
            }
        }

        public List<Order> GetOrdersByUserId(int userId)
        {
            List<Order> orders = new List<Order>();
            string query = "SELECT id, order_date, status, total_price FROM [Order] WHERE fk_user_id = @UserId";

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
                                Order order = new Order(
                                    reader.GetInt32(0),   // Id
                                    null,                // User 
                                    reader.GetDateTime(1), // OrderDate
                                    reader.GetDecimal(3), // TotalPrice
                                    Enum.Parse<OrderStatus>(reader.GetString(2)) // Status
                                );
                                orders.Add(order);
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error while retrieving orders from the database.", ex);
            }

            return orders;
        }

        public void AddOrderItem(OrderItem orderItem)
        {
            string query = "INSERT INTO OrderItem (fk_order_id, fk_product_id, quantity) " +
                           "VALUES (@OrderId, @ProductId, @Quantity)";

            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@OrderId", orderItem.Order.Id);
                        command.Parameters.AddWithValue("@ProductId", orderItem.Product.Id);
                        command.Parameters.AddWithValue("@Quantity", orderItem.Quantity);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error while adding an order item to the database.", ex);
            }
        }
        public Order GetCartByUserId(int userId)
{
    string query = "SELECT id, order_date, status, total_price FROM [Order] " +
                   "WHERE fk_user_id = @UserId AND status = @Status";

    try
    {
        using (SqlConnection connection = GetConnection())
        {
            connection.Open();
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@UserId", userId);
                command.Parameters.AddWithValue("@Status", OrderStatus.Cart.ToString());

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Order(
                            reader.GetInt32(0), // Id
                            null,              // User
                            reader.GetDateTime(1), // OrderDate
                            reader.GetDecimal(3), // TotalPrice
                            Enum.Parse<OrderStatus>(reader.GetString(2)) // Status
                        );
                    }
                }
            }
        }
    }
    catch (SqlException ex)
    {
        throw new Exception("Error while retrieving the cart order from the database.", ex);
    }

    return null;
}

    }
}
