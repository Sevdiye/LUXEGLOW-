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


        public decimal CalculateTotalAmount(List<OrderItem> orderItems)
        {
            decimal totalAmount = 0m;
            foreach (var orderItem in orderItems)
            {
                totalAmount += orderItem.Quantity * orderItem.Product.Price;
            }
            return totalAmount;
        }

        // Add a new order, including address
        public int AddOrder(Order order)
        {
            string query = @"
            INSERT INTO [Order] (fk_user_id, order_date, status, total_price, address) 
            VALUES (@UserId, @OrderDate, @Status, @TotalPrice, @Address);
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
                        command.Parameters.AddWithValue("@TotalPrice", CalculateTotalAmount(order.OrderItems));

                        // Handle null or empty address
                        command.Parameters.AddWithValue("@Address", string.IsNullOrEmpty(order.Address) ? DBNull.Value : (object)order.Address);

                        return Convert.ToInt32(command.ExecuteScalar());
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error while adding an order to the database.", ex);
            }
        }

        // Fetch orders by user ID
        public List<Order> GetOrdersByUserId(int userId)
        {
            List<Order> orders = new List<Order>();
            string query = "SELECT id, order_date, status, total_price, address FROM [Order] WHERE fk_user_id = @UserId";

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
                                    null,                 // User (to be fetched separately)
                                    reader.GetDateTime(1), // OrderDate
                                    reader.IsDBNull(3) ? 0m : reader.GetDecimal(3), // TotalAmount
                                    Enum.Parse<OrderStatus>(reader.GetString(2)), // Status
                                    reader.IsDBNull(4) ? null : reader.GetString(4) // Address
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

        // Add an order item and update total price
        public void AddOrderItem(OrderItem orderItem)
        {
            string query = @"
            INSERT INTO OrderItem (fk_order_id, fk_product_id, quantity) 
            VALUES (@OrderId, @ProductId, @Quantity);
            
            UPDATE [Order]
            SET total_price = @TotalPrice
            WHERE id = @OrderId;";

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

                        // Recalculate total amount for the order
                        orderItem.Order.AddOrderItem(orderItem);

                        // Update total amount in the database
                        command.Parameters.AddWithValue("@TotalPrice", orderItem.Order.TotalAmount);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error while adding an order item to the database.", ex);
            }
        }

        // Fetch order items for a specific order
        public List<OrderItem> GetOrderItemsByOrderId(int orderId)
        {
            List<OrderItem> orderItems = new List<OrderItem>();
            string query = @"
    SELECT p.id, p.name, p.price, p.description, p.fk_category_id, p.quantity, p.type, p.image, 
           oi.quantity 
    FROM Product p 
    JOIN OrderItem oi ON p.id = oi.fk_product_id 
    WHERE oi.fk_order_id = @OrderId";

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

                                // Fetch the Category object
                                Category category = new CategoryDAO().GetCategoryById(categoryId);

                                // Create the Product object
                                Product product = new Product(
                                    productId,
                                    name,
                                    price,
                                    description,
                                    category,  // Pass the Category object here
                                    quantity,
                                    type,
                                    image
                                );

                                // Create the OrderItem object and add it to the list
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


        // Fetch the user's cart (order with 'Cart' status)
        public Order GetCartByUserId(int userId)
        {
            string query = @"
            SELECT id, order_date, status, total_price, address 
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
                                var user = new UserDAO().GetUserById(userId); // Ensure GetUserById exists
                                return new Order(
                                    reader.GetInt32(0),  // Id
                                    user,                // User
                                    reader.GetDateTime(1), // OrderDate
                                    reader.IsDBNull(3) ? 0m : reader.GetDecimal(3), // TotalPrice
                                    Enum.Parse<OrderStatus>(reader.GetString(2)), // Status
                                    reader.IsDBNull(4) ? null : reader.GetString(4)  // Address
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
