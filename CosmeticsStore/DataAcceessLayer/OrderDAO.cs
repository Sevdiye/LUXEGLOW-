using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Entity;

namespace DataAcceessLayer
{
    public class OrderDAO : DatabaseConnection, IOrderDAO
    {
        public Order CreateCart(int userId)
        {
            string query = "INSERT INTO [Order] (fk_user_id, order_date, status, total_price) OUTPUT INSERTED.id VALUES (@UserId, GETDATE(), @Status, 0)";

            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserId", userId);
                        command.Parameters.AddWithValue("@Status", OrderStatus.Cart.ToString());

                        int orderId = (int)command.ExecuteScalar(); // Get the newly created Order ID
                        return new Order(orderId, null, DateTime.Now, 0, OrderStatus.Cart, null, new List<OrderItem>()); // Pass an empty list for OrderItems
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error while creating a new cart in the database.", ex);
            }
        }


        public void AddOrderItem(Order order, Product product, int quantity)
        {
            // Check if the provided order is null or has a Cart status
            if (order == null || order.Status == OrderStatus.Cart)
            {
                throw new ArgumentException("The provided order is either null or already a cart order.");
            }

            // Now that we have a valid order, add the product
            string query = "INSERT INTO OrderItem (fk_order_id, fk_product_id, quantity) VALUES (@OrderId, @ProductId, @Quantity)";

            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@OrderId", order.Id);  // Use the order's ID for the order item
                        command.Parameters.AddWithValue("@ProductId", product.Id);
                        command.Parameters.AddWithValue("@Quantity", quantity);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error while adding an order item to the database.", ex);
            }

            // Update the total amount for the order
            order.OrderItems.Add(new OrderItem(order, product, quantity));
            UpdateOrderTotalAmount(order);  // Recalculate and update the total amount
        }


        public Order GetCartByUserId(int userId)
        {
            string query = "SELECT id, order_date, total_price FROM [Order] WHERE fk_user_id = @UserId AND status = @Status";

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
                                int orderId = reader.GetInt32(0);

                                // Safely handle potential NULL values for order_date
                                DateTime orderDate = reader.IsDBNull(1) ? default(DateTime) : reader.GetDateTime(1);

                                // Safely handle potential NULL values for total_price
                                decimal totalAmount = reader.IsDBNull(2) ? 0.0m : reader.GetDecimal(2);

                                // Get the items associated with this order
                                List<OrderItem> items = GetOrderItemsByOrderId(orderId);

                                // Return the Order object with the retrieved data
                                return new Order(orderId, null, orderDate, totalAmount, OrderStatus.Cart, null, items);
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error while retrieving the cart from the database.", ex);
            }

            return null;
        }



        public List<OrderItem> GetOrderItemsByOrderId(int orderId)
        {
            List<OrderItem> orderItems = new List<OrderItem>();
            string query = @"
        SELECT 
            p.name, 
            p.price, 
            oi.quantity, 
            oi.fk_product_id
        FROM OrderItem oi
        JOIN Product p ON oi.fk_product_id = p.id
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
                                // Extract product details from the query result
                                string productName = reader.GetString(0);  // Product Name
                                decimal productPrice = reader.GetDecimal(1);  // Product Price
                                int quantity = reader.GetInt32(2);  // Quantity

                                // Initialize Product object
                                Product product = new Product(
                                    reader.GetInt32(3),  // Product Id
                                    productName,
                                    productPrice,
                                    null,  // Description
                                    null,  // Category
                                    0,     // Quantity
                                    "",    // Type
                                    null   // Image
                                );

                                // Initialize OrderItem with the product and quantity
                                OrderItem orderItem = new OrderItem(null, product, quantity); // 'null' for Order since it's already fetched by orderId
                                orderItems.Add(orderItem);
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error while retrieving order items from the database.", ex);
            }

            return orderItems;
        }




        public void UpdateOrderTotalAmount(Order order)
        {
            decimal totalAmount = 0;
            foreach (var item in order.OrderItems)
            {
                totalAmount += item.Product.Price * item.Quantity;
            }

            string query = "UPDATE [Order] SET total_price = @TotalAmount WHERE id = @OrderId";

            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@TotalAmount", totalAmount);
                        command.Parameters.AddWithValue("@OrderId", order.Id);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error while updating the total amount of the order.", ex);
            }
        }
        public List<Order> GetOrdersByUserId(int userId)
        {
            List<Order> orders = new List<Order>();
            string query = "SELECT id, order_date, total_price, status FROM [Order] WHERE fk_user_id = @UserId AND status != @Status";  // Exclude Cart status

            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserId", userId);
                        command.Parameters.AddWithValue("@Status", OrderStatus.Cart.ToString());  // Exclude 'Cart' status

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int orderId = reader.GetInt32(0);
                                DateTime orderDate = reader.IsDBNull(1) ? DateTime.MinValue : reader.GetDateTime(1); // Provide default value
                                decimal totalAmount = reader.IsDBNull(2) ? 0m : reader.GetDecimal(2); // Provide default value
                                OrderStatus status = Enum.Parse<OrderStatus>(reader.GetString(3));

                                // Get items for the order
                                List<OrderItem> items = GetOrderItemsByOrderId(orderId);
                                orders.Add(new Order(orderId, null, orderDate, totalAmount, status, null, items));
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error while retrieving orders for user from the database.", ex);
            }

            return orders;
        }


        // Get the purchase count for each product category across all orders
        public Dictionary<string, int> GetProductCategoryPurchaseCount()
        {
            Dictionary<string, int> categoryCount = new Dictionary<string, int>();
            string query = "SELECT p.category, COUNT(*) FROM OrderItem oi JOIN Product p ON oi.fk_product_id = p.id GROUP BY p.category";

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
                                string category = reader.GetString(0);
                                int count = reader.GetInt32(1);
                                categoryCount[category] = count;
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error while retrieving product category purchase count.", ex);
            }

            return categoryCount;
        }

        public List<Order> GetAllOrders()
        {
            List<Order> orders = new List<Order>();
            string query = "SELECT TOP (1000) [id], [fk_user_id], [order_date], [status], [total_price], [Address] FROM [dbi524069_luxeglow].[dbo].[Order]";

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
                                int orderId = reader.GetInt32(0);
                                DateTime orderDate = reader.GetDateTime(2);
                                decimal totalAmount = reader.GetDecimal(4);
                                string address = reader.IsDBNull(5) ? null : reader.GetString(5); // Handle potential null addresses

                                // Use Enum.TryParse to safely parse the status
                                OrderStatus status;
                                string statusString = reader.GetString(3);
                                if (!Enum.TryParse(statusString, true, out status))
                                {
                                    status = OrderStatus.Pending; // Default to Pending if parsing fails
                                }

                                List<OrderItem> items = GetOrderItemsByOrderId(orderId);
                                orders.Add(new Order(orderId, null, orderDate, totalAmount, status, address, items));
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error while retrieving all orders from the database.", ex);
            }

            return orders;
        }

        public Order GetOrderById(int orderId)
        {
            string query = "SELECT [id], [fk_user_id], [order_date], [status], [total_price], [Address] FROM [dbi524069_luxeglow].[dbo].[Order] WHERE id = @OrderId";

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
                            if (reader.Read())
                            {
                                DateTime orderDate = reader.GetDateTime(2);
                                decimal totalAmount = reader.GetDecimal(4);
                                string address = reader.IsDBNull(5) ? null : reader.GetString(5); // Handle potential null addresses

                                // Use Enum.TryParse to safely parse the status
                                OrderStatus status;
                                string statusString = reader.GetString(3);
                                if (!Enum.TryParse(statusString, true, out status))
                                {
                                    status = OrderStatus.Pending; // Default to Pending if parsing fails
                                }

                                List<OrderItem> items = GetOrderItemsByOrderId(orderId);
                                return new Order(orderId, null, orderDate, totalAmount, status, address, items);
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error while retrieving order by ID.", ex);
            }

            return null; // Return null if the order was not found
        }


        public bool CancelOrder(int orderId)
        {
            string query = "UPDATE Orders SET Status = 'Cancelled' WHERE Id = @OrderId";

            using (SqlConnection connection = GetConnection())
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@OrderId", orderId);

                    int rowsAffected = command.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
        }

    }
}
