using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using DataAcceessLayer;
using Entity;

namespace DataAcceessLayer
{
    public class OrderDAO : DatabaseConnection, IOrderDAO
    {
        private readonly IProductDAO _productDAO;

        public OrderDAO(IProductDAO productDAO)
        {
            _productDAO = productDAO;
        }
        public int AddOrder(Order order)
        {
            string query = @"
        INSERT INTO [Order] (fk_user_id, order_date, status, total_price) 
        VALUES (@UserId, @OrderDate, @Status, @TotalPrice);
        SELECT SCOPE_IDENTITY();";  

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

                        // Get the generated ID and set it on the Order object
                        return Convert.ToInt32(command.ExecuteScalar());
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
                                    reader.GetDecimal(3), // TotalAmount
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
            string query = @"
        INSERT INTO OrderItem (fk_order_id, fk_product_id, quantity) 
        VALUES (@OrderId, @ProductId, @Quantity);";

            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@OrderId", orderItem.Order.Id);  // Use the correct Order ID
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

        public void AddOrderItem(int orderId, int productId, int quantity)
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
                        command.Parameters.AddWithValue("@OrderId", orderId);
                        command.Parameters.AddWithValue("@ProductId", productId);
                        command.Parameters.AddWithValue("@Quantity", quantity);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error while adding an order item to the database.", ex);
            }
        }

        public List<OrderItem> GetOrderItemsByOrderId(int orderId)
        {
            List<OrderItem> orderItems = new List<OrderItem>();
            string query = "SELECT p.id, p.name, p.price, p.description, p.fk_category_id, p.quantity, p.type, p.image, " +
                           "oi.quantity FROM Product p " +
                           "JOIN OrderItem oi ON p.id = oi.fk_product_id " +
                           "WHERE oi.fk_order_id = @OrderId";

            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@OrderId", orderId);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int productId = reader.GetInt32(0);
                                string name = reader.GetString(1);
                                decimal price = reader.GetDecimal(2);
                                string description = reader.GetString(3);
                                int categoryId = reader.GetInt32(4);
                                int quantity = reader.GetInt32(5);
                                string type = reader.GetString(6);
                                byte[] image = (byte[])reader[7];
                                int orderItemQuantity = reader.GetInt32(8);

                                // Retrieve category
                                Category category = new CategoryDAO().GetCategoryById(categoryId);

                                Product product;
                                if (type == "Makeup")
                                {
                                    product = new ProductDAO().GetMakeupById(productId, name, price, description, category, quantity, image);
                                }
                                else if (type == "Skincare")
                                {
                                    product = new ProductDAO().GetSkincareById(productId, name, price, description, category, quantity, image);
                                }
                                else
                                {
                                    product = new Product(productId, name, price, description, category, quantity, type, image);
                                }

                                OrderItem orderItem = new OrderItem(null, product, orderItemQuantity);
                                orderItems.Add(orderItem);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error while retrieving order items from the database.", ex);
            }

            return orderItems;
        }




        public Order GetCartByUserId(int userId)
        {
            string query = @"
        SELECT id, order_date, status, total_price 
        FROM [Order]
        WHERE fk_user_id = @UserId AND status = @Status";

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
                                // Make sure to fetch the User by ID
                                var user = new UserDAO().GetUserById(userId); // Ensure GetUserById exists
                                return new Order(
                                    reader.GetInt32(0),  // Id
                                    user,               // User (populate this)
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
