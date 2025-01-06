using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Entity;

namespace DataAcceessLayer
{
    public class OrderDAO : DatabaseConnection, IOrderDAO
    {
        public void AddItemToCart(int userId, int productId, int quantity)
        {
            string checkCartQuery = "SELECT id, total_price FROM [Order] WHERE fk_user_id = @UserId AND status = @Status";
            string createOrderQuery = @"
        INSERT INTO [Order] (fk_user_id, status, order_date, total_price, address)
        VALUES (@UserId, @Status, NULL, 0.0, NULL);
        SELECT SCOPE_IDENTITY();";
            string checkOrderItemQuery = "SELECT quantity FROM OrderItem WHERE fk_order_id = @OrderId AND fk_product_id = @ProductId";
            string updateOrderItemQuery = "UPDATE OrderItem SET quantity = @NewQuantity WHERE fk_order_id = @OrderId AND fk_product_id = @ProductId";
            string insertOrderItemQuery = @"
        INSERT INTO OrderItem (fk_order_id, fk_product_id, quantity)
        VALUES (@OrderId, @ProductId, @Quantity)";
            string getProductPriceQuery = "SELECT price FROM Product WHERE id = @ProductId";
            string updateOrderTotalQuery = "UPDATE [Order] SET total_price = @NewTotalPrice WHERE id = @OrderId";

            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();

                    // Step 1: Check if a "Cart" order already exists for the user
                    int orderId;
                    decimal currentTotalPrice = 0;
                    using (SqlCommand checkCartCommand = new SqlCommand(checkCartQuery, connection))
                    {
                        checkCartCommand.Parameters.AddWithValue("@UserId", userId);
                        checkCartCommand.Parameters.AddWithValue("@Status", OrderStatus.Cart.ToString());

                        using (SqlDataReader reader = checkCartCommand.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                orderId = reader.GetInt32(0);
                                currentTotalPrice = reader.GetDecimal(1);
                            }
                            else
                            {
                                orderId = 0;
                            }
                        }
                    }

                    // Step 2: If no existing cart, create a new order
                    if (orderId == 0)
                    {
                        using (SqlCommand createOrderCommand = new SqlCommand(createOrderQuery, connection))
                        {
                            createOrderCommand.Parameters.AddWithValue("@UserId", userId);
                            createOrderCommand.Parameters.AddWithValue("@Status", OrderStatus.Cart.ToString());

                            orderId = Convert.ToInt32(createOrderCommand.ExecuteScalar());
                        }
                    }

                    // Step 3: Get the price of the product
                    decimal productPrice;
                    using (SqlCommand getProductPriceCommand = new SqlCommand(getProductPriceQuery, connection))
                    {
                        getProductPriceCommand.Parameters.AddWithValue("@ProductId", productId);

                        object result = getProductPriceCommand.ExecuteScalar();
                        if (result == null)
                        {
                            throw new Exception("Product not found in the database.");
                        }

                        productPrice = Convert.ToDecimal(result);
                    }

                    // Step 4: Check if the product is already in the cart
                    int existingQuantity = 0;
                    using (SqlCommand checkOrderItemCommand = new SqlCommand(checkOrderItemQuery, connection))
                    {
                        checkOrderItemCommand.Parameters.AddWithValue("@OrderId", orderId);
                        checkOrderItemCommand.Parameters.AddWithValue("@ProductId", productId);

                        object result = checkOrderItemCommand.ExecuteScalar();
                        existingQuantity = result != null ? Convert.ToInt32(result) : 0;
                    }

                    // Step 5: Update or Insert OrderItem
                    if (existingQuantity > 0)
                    {
                        // Update quantity in OrderItem
                        int newQuantity = existingQuantity + quantity;
                        using (SqlCommand updateOrderItemCommand = new SqlCommand(updateOrderItemQuery, connection))
                        {
                            updateOrderItemCommand.Parameters.AddWithValue("@NewQuantity", newQuantity);
                            updateOrderItemCommand.Parameters.AddWithValue("@OrderId", orderId);
                            updateOrderItemCommand.Parameters.AddWithValue("@ProductId", productId);

                            updateOrderItemCommand.ExecuteNonQuery();
                        }

                        // Update the total price
                        decimal addedAmount = productPrice * quantity;
                        currentTotalPrice += addedAmount;
                    }
                    else
                    {
                        // Insert new OrderItem
                        using (SqlCommand insertOrderItemCommand = new SqlCommand(insertOrderItemQuery, connection))
                        {
                            insertOrderItemCommand.Parameters.AddWithValue("@OrderId", orderId);
                            insertOrderItemCommand.Parameters.AddWithValue("@ProductId", productId);
                            insertOrderItemCommand.Parameters.AddWithValue("@Quantity", quantity);

                            insertOrderItemCommand.ExecuteNonQuery();
                        }

                        // Update the total price
                        decimal addedAmount = productPrice * quantity;
                        currentTotalPrice += addedAmount;
                    }

                    // Step 6: Update the total price in the Order table
                    using (SqlCommand updateOrderTotalCommand = new SqlCommand(updateOrderTotalQuery, connection))
                    {
                        updateOrderTotalCommand.Parameters.AddWithValue("@NewTotalPrice", currentTotalPrice);
                        updateOrderTotalCommand.Parameters.AddWithValue("@OrderId", orderId);

                        updateOrderTotalCommand.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error while adding item to the cart.", ex);
            }
        }


        private decimal CalculateTotalAmount(int orderId, SqlConnection connection)
        {
            string queryTotalAmount = "SELECT SUM(oi.quantity * p.price) FROM OrderItem oi " +
                                      "INNER JOIN Product p ON oi.fk_product_id = p.id " +
                                      "WHERE oi.fk_order_id = @OrderId";
            using (SqlCommand command = new SqlCommand(queryTotalAmount, connection))
            {
                command.Parameters.AddWithValue("@OrderId", orderId);

                object result = command.ExecuteScalar();
                return result != DBNull.Value ? Convert.ToDecimal(result) : 0.0m;
            }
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
                              
                                string productName = reader.GetString(0); 
                                decimal productPrice = reader.GetDecimal(1);  
                                int quantity = reader.GetInt32(2); 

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

                                OrderItem orderItem = new OrderItem(null, product, quantity); 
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
                        command.Parameters.AddWithValue("@Status", OrderStatus.Cart.ToString());  

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int orderId = reader.GetInt32(0);
                                DateTime orderDate = reader.IsDBNull(1) ? DateTime.MinValue : reader.GetDateTime(1);
                                decimal totalAmount = reader.IsDBNull(2) ? 0m : reader.GetDecimal(2); 
                                OrderStatus status = Enum.Parse<OrderStatus>(reader.GetString(3));

                             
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
            string query = @"
        SELECT o.id, o.fk_user_id, o.order_date, o.status, o.total_price, o.address
        FROM [Order] o";

            List<Order> orders = new List<Order>();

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
                                int userId = reader.GetInt32(1);
                                DateTime orderDate = reader.IsDBNull(2) ? DateTime.MinValue : reader.GetDateTime(2);
                                OrderStatus status = Enum.Parse<OrderStatus>(reader.GetString(3));
                                decimal totalAmount = reader.IsDBNull(4) ? 0m : reader.GetDecimal(4);
                                string address = reader.IsDBNull(5) ? null : reader.GetString(5);

                                // Get the user associated with the order
                                var user = new UserEntity(
                                    userId,
                                    "", // First Name (You may want to modify to fetch these details)
                                    "", // Last Name (You may want to modify to fetch these details)
                                    null,
                                    null,
                                    null,
                                    null,
                                    null,
                                    UserRole.Customer
                                );

                                // Get the items associated with this order
                                List<OrderItem> items = GetOrderItemsByOrderId(reader.GetInt32(0));

                                // Create and add the Order object to the list
                                orders.Add(new Order(
                                    reader.GetInt32(0),
                                    user,
                                    orderDate,
                                    totalAmount,
                                    status,
                                    address,
                                    items
                                ));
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


        public void CancelOrder(int orderId)
        {
            string query = "UPDATE [Order] SET Status = 'Cancelled' WHERE Id = @OrderId";
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@OrderId", orderId);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error while canceling the order.", ex);
            }
        }


        public void RemoveOrderItem(int orderId, int productId)
        {
            string queryDeleteItem = "DELETE FROM OrderItem WHERE fk_order_id = @OrderId AND fk_product_id = @ProductId";

            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(queryDeleteItem, connection))
                    {
                        command.Parameters.AddWithValue("@OrderId", orderId);
                        command.Parameters.AddWithValue("@ProductId", productId);

                        command.ExecuteNonQuery();
                    }
                }

                // Recalculate total price after removal
                UpdateOrderTotalAmount(orderId);
            }
            catch (SqlException ex)
            {
                throw new Exception("Error while removing the item from the cart.", ex);
            }
        }

        public void UpdateOrderItemQuantity(int orderId, int productId, int newQuantity)
        {
            if (newQuantity <= 0)
            {
                // If quantity is 0 or less, remove the item
                RemoveOrderItem(orderId, productId);
            }
            else
            {
                // Update quantity in the cart
                string queryUpdateQuantity = "UPDATE OrderItem SET quantity = @Quantity WHERE fk_order_id = @OrderId AND fk_product_id = @ProductId";

                try
                {
                    using (SqlConnection connection = GetConnection())
                    {
                        connection.Open();
                        using (SqlCommand command = new SqlCommand(queryUpdateQuantity, connection))
                        {
                            command.Parameters.AddWithValue("@Quantity", newQuantity);
                            command.Parameters.AddWithValue("@OrderId", orderId);
                            command.Parameters.AddWithValue("@ProductId", productId);

                            command.ExecuteNonQuery();
                        }
                    }

                    // Recalculate total price after quantity update
                    UpdateOrderTotalAmount(orderId);
                }
                catch (SqlException ex)
                {
                    throw new Exception("Error while updating the order item quantity.", ex);
                }
            }
        }


        public void UpdateOrderTotalAmount(int orderId)
        {
            string queryUpdateTotalPrice = "UPDATE [Order] SET total_price = @TotalPrice WHERE id = @OrderId";

            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    decimal totalAmount = CalculateTotalAmount(orderId, connection);

                    using (SqlCommand command = new SqlCommand(queryUpdateTotalPrice, connection))
                    {
                        command.Parameters.AddWithValue("@TotalPrice", totalAmount);
                        command.Parameters.AddWithValue("@OrderId", orderId);

                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error while updating the total amount of the order.", ex);
            }
        }

        public void UpdateOrderAddress(int orderId, string address)
        {
            string query = "UPDATE [Order] SET Address = @Address WHERE id = @OrderId";

            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Address", address);
                        command.Parameters.AddWithValue("@OrderId", orderId);

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected == 0)
                        {
                            throw new Exception($"Order with ID {orderId} not found or address update failed.");
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error while updating the order address.", ex);
            }
        }
        public void UpdateOrderStatus(int orderId, OrderStatus status)
        {
            string query = "UPDATE [Order] SET status = @Status WHERE id = @OrderId";

            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Status", status.ToString());
                        command.Parameters.AddWithValue("@OrderId", orderId);

                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error updating the order status in the database.", ex);
            }
        }
        public void SetOrderDate(int orderId, DateTime orderDate)
        {
            string query = "UPDATE [Order] SET order_date = @OrderDate WHERE id = @OrderId";

            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();

                    // Prepare the SQL command to update the order date
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@OrderId", orderId);
                        command.Parameters.AddWithValue("@OrderDate", orderDate);

                        // Execute the update command
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error while setting the order date.", ex);
            }
        }
        public void UpdateProductQuantity(int productId, int quantity)
        {
            string query = "UPDATE Product SET quantity = quantity - @Quantity WHERE id = @ProductId AND quantity >= @Quantity";

            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Quantity", quantity);
                        command.Parameters.AddWithValue("@ProductId", productId);

                        int rowsAffected = command.ExecuteNonQuery();
                        if (rowsAffected == 0)
                        {
                            throw new Exception($"Product with ID {productId} does not have enough stock.");
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error while deducting product quantity.", ex);
            }
        }
        public int GetOrderCountByUserId(int userId)
        {
            int orderCount = 0;

            string query = @"
        SELECT COUNT(*) 
        FROM [Order] 
        WHERE fk_user_id = @UserId 
        AND status NOT IN ('Cart', 'Canceled')";

            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserId", userId);
                        orderCount = (int)command.ExecuteScalar();
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error while retrieving order count by user ID.", ex);
            }

            return orderCount;
        }
    }
}
