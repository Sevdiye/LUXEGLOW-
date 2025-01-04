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

        //public void AddOrderItem(Order order, Product product, int quantity)
        //{
        //    // Check if the order or user is null
        //    if (order == null)
        //    {
        //        throw new ArgumentNullException(nameof(order), "Order cannot be null.");
        //    }

        //    if (order.User == null)
        //    {
        //        throw new ArgumentNullException(nameof(order.User), "Order User cannot be null.");
        //    }

        //    string queryCartExists = "SELECT id FROM [Order] WHERE fk_user_id = @UserId AND status = @Status";

        //    try
        //    {
        //        using (SqlConnection connection = GetConnection())
        //        {
        //            connection.Open();

        //            // Check if the cart already exists
        //            int orderId = 0;
        //            using (SqlCommand command = new SqlCommand(queryCartExists, connection))
        //            {
        //                command.Parameters.AddWithValue("@UserId", order.User.Id); // Check that order.User is not null
        //                command.Parameters.AddWithValue("@Status", OrderStatus.Cart.ToString());

        //                object result = command.ExecuteScalar();
        //                if (result != null)
        //                {
        //                    // Cart exists, get the orderId
        //                    orderId = Convert.ToInt32(result);
        //                }
        //            }

        //            // If no cart exists, create a new order
        //            if (orderId == 0)
        //            {
        //                // Insert a new order with "Cart" status
        //                string queryCreateOrder = "INSERT INTO [Order] (fk_user_id, order_date, status, total_price, Address) " +
        //                                           "VALUES (@UserId, @OrderDate, @Status, @TotalPrice, @Address); SELECT SCOPE_IDENTITY()";
        //                using (SqlCommand command = new SqlCommand(queryCreateOrder, connection))
        //                {
        //                    command.Parameters.AddWithValue("@UserId", order.User.Id);  // Ensure order.User is not null
        //                    command.Parameters.AddWithValue("@OrderDate", DateTime.Now);
        //                    command.Parameters.AddWithValue("@Status", OrderStatus.Cart.ToString());
        //                    command.Parameters.AddWithValue("@TotalPrice", 0.0m); // Set initial price to 0
        //                    command.Parameters.AddWithValue("@Address", order.User.Address); // Ensure Address is valid in order.User

        //                    orderId = Convert.ToInt32(command.ExecuteScalar());
        //                }
        //            }

        //            // Now check if the product is already in the order's items
        //            string queryProductExists = "SELECT id FROM OrderItem WHERE fk_order_id = @OrderId AND fk_product_id = @ProductId";
        //            bool productExists = false;
        //            using (SqlCommand command = new SqlCommand(queryProductExists, connection))
        //            {
        //                command.Parameters.AddWithValue("@OrderId", orderId);
        //                command.Parameters.AddWithValue("@ProductId", product.Id);

        //                object result = command.ExecuteScalar();
        //                if (result != null)
        //                {
        //                    // Product exists in the cart, update the quantity
        //                    productExists = true;
        //                }
        //            }

        //            // If the product exists, update the quantity
        //            if (productExists)
        //            {
        //                string queryUpdateQuantity = "UPDATE OrderItem SET quantity = quantity + @Quantity " +
        //                                              "WHERE fk_order_id = @OrderId AND fk_product_id = @ProductId";
        //                using (SqlCommand command = new SqlCommand(queryUpdateQuantity, connection))
        //                {
        //                    command.Parameters.AddWithValue("@Quantity", quantity);
        //                    command.Parameters.AddWithValue("@OrderId", orderId);
        //                    command.Parameters.AddWithValue("@ProductId", product.Id);

        //                    command.ExecuteNonQuery();
        //                }
        //            }
        //            else
        //            {
        //                // If the product does not exist, insert a new OrderItem
        //                string queryInsertItem = "INSERT INTO OrderItem (fk_order_id, fk_product_id, quantity) " +
        //                                          "VALUES (@OrderId, @ProductId, @Quantity)";
        //                using (SqlCommand command = new SqlCommand(queryInsertItem, connection))
        //                {
        //                    command.Parameters.AddWithValue("@OrderId", orderId);
        //                    command.Parameters.AddWithValue("@ProductId", product.Id);
        //                    command.Parameters.AddWithValue("@Quantity", quantity);

        //                    command.ExecuteNonQuery();
        //                }
        //            }

        //            // Update the total price for the order
        //            decimal totalAmount = CalculateTotalAmount(orderId, connection);
        //            string queryUpdateTotalPrice = "UPDATE [Order] SET total_price = @TotalPrice WHERE id = @OrderId";
        //            using (SqlCommand command = new SqlCommand(queryUpdateTotalPrice, connection))
        //            {
        //                command.Parameters.AddWithValue("@TotalPrice", totalAmount);
        //                command.Parameters.AddWithValue("@OrderId", orderId);

        //                command.ExecuteNonQuery();
        //            }
        //        }
        //    }
        //    catch (SqlException ex)
        //    {
        //        throw new Exception("Error while adding the order item.", ex);
        //    }
        //}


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

                        // Ensure the update runs, no need to check rows if you don't care for feedback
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
    }
}
