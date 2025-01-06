using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using DataAcceessLayer;
using Entity;

namespace DataAcceessLayer
{
    public class ProductDAO : DatabaseConnection, IProductDAO
    {
        public void AddProduct(Product product)
        {
            try
            {
                string query = "INSERT INTO Product (Name, Price, Description, fk_category_id, Quantity, Type, Image) VALUES (@Name, @Price, @Description, @CategoryId, @Quantity, @Type, @Image); SELECT SCOPE_IDENTITY();";

                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Name", product.Name);
                        command.Parameters.AddWithValue("@Price", product.Price);
                        command.Parameters.AddWithValue("@Description", product.Description);
                        command.Parameters.AddWithValue("@CategoryId", product.Category.Id);
                        command.Parameters.AddWithValue("@Quantity", product.Quantity);
                        command.Parameters.AddWithValue("@Type", product.Type);
                        command.Parameters.AddWithValue("@Image", product.Image);

                        int productId = Convert.ToInt32(command.ExecuteScalar());

                        if (product is Makeup makeup)
                        {
                            AddMakeupProduct(makeup, productId);
                        }
                        else if (product is Skincare skincare)
                        {
                            AddSkincareProduct(skincare, productId);
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                throw new Exception("Error while adding the product.", ex);
            }
        }

        private void AddMakeupProduct(Makeup makeup, int productId)
        {
            try
            {
                string query = "INSERT INTO Makeup (fk_id, Color, FinishType, Coverage) VALUES (@ProductId, @Color, @FinishType, @Coverage)";

                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ProductId", productId);
                        command.Parameters.AddWithValue("@Color", makeup.Color);
                        command.Parameters.AddWithValue("@FinishType", makeup.FinishType.ToString());
                        command.Parameters.AddWithValue("@Coverage", makeup.Coverage.ToString());
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error while adding the makeup product details.", ex);
            }
        }

        private void AddSkincareProduct(Skincare skincare, int productId)
        {
            try
            {
                string query = "INSERT INTO Skincare (fk_id, SkinType, HowToUse) VALUES (@ProductId, @SkinType, @HowToUse)";

                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ProductId", productId);
                        command.Parameters.AddWithValue("@SkinType", skincare.SkinType.ToString());
                        command.Parameters.AddWithValue("@HowToUse", skincare.HowToUse);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error while adding the skincare product details.", ex);
            }
        }

        public void UpdateProduct(Product product)
        {
            try
            {
                // Remove the category from the query since you're not updating it
                string query = "UPDATE Product SET Name = @Name, Price = @Price, Description = @Description, Quantity = @Quantity, Type = @Type, Image = @Image WHERE Id = @Id";

                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // Add parameters, excluding CategoryId
                        command.Parameters.AddWithValue("@Id", product.Id);
                        command.Parameters.AddWithValue("@Name", product.Name);
                        command.Parameters.AddWithValue("@Price", product.Price);
                        command.Parameters.AddWithValue("@Description", product.Description);
                        command.Parameters.AddWithValue("@Quantity", product.Quantity);
                        command.Parameters.AddWithValue("@Type", product.Type);
                        command.Parameters.AddWithValue("@Image", product.Image);

                        command.ExecuteNonQuery();
                    }
                }

                // Update specific product details based on its type (Makeup or Skincare)
                if (product is Makeup makeup)
                {
                    UpdateMakeupProduct(makeup);
                }
                else if (product is Skincare skincare)
                {
                    UpdateSkincareProduct(skincare);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error while updating the product.", ex);
            }
        }



        private void UpdateMakeupProduct(Makeup makeup)
        {
            try
            {
                string query = "UPDATE Makeup SET Color = @Color, FinishType = @FinishType, Coverage = @Coverage WHERE fk_id = @ProductId";

                using (SqlConnection connection = GetConnection())
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ProductId", makeup.Id);
                        command.Parameters.AddWithValue("@Color", makeup.Color);
                        command.Parameters.AddWithValue("@FinishType", makeup.FinishType.ToString());
                        command.Parameters.AddWithValue("@Coverage", makeup.Coverage.ToString());
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error while updating the makeup product details.", ex);
            }
        }

        private void UpdateSkincareProduct(Skincare skincare)
        {
            try
            {
                string query = "UPDATE Skincare SET SkinType = @SkinType, HowToUse = @HowToUse WHERE fk_id = @ProductId";

                using (SqlConnection connection = GetConnection())
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ProductId", skincare.Id);
                        command.Parameters.AddWithValue("@SkinType", skincare.SkinType.ToString());
                        command.Parameters.AddWithValue("@HowToUse", skincare.HowToUse);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error while updating the skincare product details.", ex);
            }
        }

        public void DeleteProduct(int productId)
        {
            try
            {
                
                string productTypeQuery = "SELECT Type FROM Product WHERE Id = @Id";

                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();

                    string productType = string.Empty;

                    
                    using (SqlCommand command = new SqlCommand(productTypeQuery, connection))
                    {
                        command.Parameters.AddWithValue("@Id", productId);
                        object result = command.ExecuteScalar();
                        if (result != null)
                        {
                            productType = result.ToString();
                        }
                    }

                 
                    if (productType == "Makeup")
                    {
                        string deleteMakeupQuery = "DELETE FROM Makeup WHERE fk_id = @ProductId";
                        using (SqlCommand command = new SqlCommand(deleteMakeupQuery, connection))
                        {
                            command.Parameters.AddWithValue("@ProductId", productId);
                            command.ExecuteNonQuery();
                        }
                    }
                    else if (productType == "Skincare")
                    {
                        string deleteSkincareQuery = "DELETE FROM Skincare WHERE fk_id = @ProductId";
                        using (SqlCommand command = new SqlCommand(deleteSkincareQuery, connection))
                        {
                            command.Parameters.AddWithValue("@ProductId", productId);
                            command.ExecuteNonQuery();
                        }
                    }

                   
                    string deleteProductQuery = "DELETE FROM Product WHERE Id = @Id";
                    using (SqlCommand command = new SqlCommand(deleteProductQuery, connection))
                    {
                        command.Parameters.AddWithValue("@Id", productId);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error while deleting the product with ID {productId}.", ex);
            }
        }

        public Product GetProductById(int productId)
        {
            string query = @"
        SELECT 
            p.Id, 
            p.Name, 
            p.Price, 
            p.Description, 
            p.fk_category_id, 
            p.Quantity, 
            p.Type, 
            p.Image, 
            c.Name AS CategoryName
        FROM Product p
        INNER JOIN Category c ON p.fk_category_id = c.Id
        WHERE p.Id = @Id";

            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", productId);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                int id = reader.GetInt32(0);
                                string name = reader.GetString(1);
                                decimal price = reader.GetDecimal(2);
                                string description = reader.GetString(3);
                                int categoryId = reader.GetInt32(4);
                                int quantity = reader.GetInt32(5);
                                string type = reader.GetString(6);
                                byte[] image = (byte[])reader["Image"];
                                string categoryName = reader.GetString(8); 

                                Category category = new Category(categoryId, categoryName, type);  

                         
                                if (type == "Makeup")
                                {
                                    return GetMakeupById(id, name, price, description, category, quantity, image);
                                }
                                else if (type == "Skincare")
                                {
                                    return GetSkincareById(id, name, price, description, category, quantity, image);
                                }
                                else
                                {
                                    return new Product(id, name, price, description, category, quantity, type, image);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching product with ID {productId}. Details: {ex.Message}", ex);
            }

            return null;
        }



        public Makeup GetMakeupById(int productId, string name, decimal price, string description, Category category, int quantity, byte[] image)
        {
            string query = "SELECT Color, FinishType, Coverage FROM Makeup WHERE fk_id = @ProductId";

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
                            if (reader.Read())
                            {
                                string color = reader.GetString(0);
                                FinishType finishType = Enum.Parse<FinishType>(reader.GetString(1));
                                Coverage coverage = Enum.Parse<Coverage>(reader.GetString(2));

                                return new Makeup(productId, name, price, description, category, quantity, "Makeup", color, finishType, coverage, image);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching makeup details for product ID {productId}. Details: {ex.Message}", ex);
            }

            return null;
        }

        public Skincare GetSkincareById(int productId, string name, decimal price, string description, Category category, int quantity, byte[] image)
        {
            string query = "SELECT SkinType, HowToUse FROM Skincare WHERE fk_id = @ProductId";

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
                            if (reader.Read())
                            {
                                SkinType skinType = Enum.Parse<SkinType>(reader.GetString(0));
                                string howToUse = reader.GetString(1);

                                return new Skincare(productId, name, price, description, category, quantity, "Skincare", skinType, howToUse, image);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching skincare details for product ID {productId}. Details: {ex.Message}", ex);
            }

            return null;
        }

        public List<Product> GetAllProducts()
        {
            List<Product> products = new List<Product>();
            string query = "SELECT Id, Name, Price, Description, fk_category_id, Quantity, Type, Image FROM Product";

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
                                int id = reader.GetInt32(0);
                                string name = reader.GetString(1);
                                decimal price = reader.GetDecimal(2);
                                string description = reader.GetString(3);
                                int categoryId = reader.GetInt32(4);
                                int quantity = reader.GetInt32(5);
                                string type = reader.GetString(6);
                                byte[] image = (byte[])reader["Image"];

                                // Retrieve the category object
                                Category category = new CategoryDAO().GetCategoryById(categoryId);

                                // Determine if the product is Makeup or Skincare and get the corresponding details
                                if (type == "Makeup")
                                {
                                    Makeup makeup = GetMakeupById(id, name, price, description, category, quantity, image);
                                    if (makeup != null)
                                    {
                                        products.Add(makeup);
                                    }
                                }
                                else if (type == "Skincare")
                                {
                                    Skincare skincare = GetSkincareById(id, name, price, description, category, quantity, image);
                                    if (skincare != null)
                                    {
                                        products.Add(skincare);
                                    }
                                }
                                else
                                {
                                    products.Add(new Product(id, name, price, description, category, quantity, type, image));
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching all products. Details: {ex.Message}", ex);
            }

            return products;
        }




        //public List<Makeup> GetAllMakeupProducts()
        //{
        //    List<Makeup> makeupProducts = new List<Makeup>();

        //    string query = "SELECT P.Id, P.Name, P.Price, P.Description, P.fk_category_id, P.Quantity, P.Image, M.Color, M.FinishType, M.Coverage " +
        //                   "FROM Product P " +
        //                   "INNER JOIN Makeup M ON P.Id = M.fk_id " +
        //                   "WHERE P.Type = 'Makeup'";
        //    try
        //    {
        //        using (SqlConnection connection = GetConnection())
        //        {
        //            connection.Open();
        //            using (SqlCommand command = new SqlCommand(query, connection))
        //            {
        //                using (SqlDataReader reader = command.ExecuteReader())
        //                {
        //                    while (reader.Read())
        //                    {
        //                        int id = reader.GetInt32(0);
        //                        string name = reader.GetString(1);
        //                        decimal price = reader.GetDecimal(2);
        //                        string description = reader.GetString(3);
        //                        int categoryId = reader.GetInt32(4);
        //                        int quantity = reader.GetInt32(5);
        //                        byte[] image = (byte[])reader["Image"];

        //                        string color = reader.GetString(7);
        //                        FinishType finishType = Enum.Parse<FinishType>(reader.GetString(8));
        //                        Coverage coverage = Enum.Parse<Coverage>(reader.GetString(9));

        //                        Category category = new CategoryDAO().GetCategoryById(categoryId);

        //                        Makeup makeup = new Makeup(id, name, price, description, category, quantity, "Makeup", color, finishType, coverage, image);
        //                        makeupProducts.Add(makeup);
        //                    }
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception($"Error fetching makeup products. Details: {ex.Message}", ex);
        //    }

        //    return makeupProducts;
        //}
        public List<Makeup> GetAllMakeupProducts(int pageNumber, int pageSize, string sortBy)
        {
            List<Makeup> makeupProducts = new List<Makeup>();

            // Modify the query to handle pagination (using OFFSET and FETCH)
            string orderByClause = sortBy switch
            {
                "NameAsc" => "ORDER BY P.Name ASC",
                "NameDesc" => "ORDER BY P.Name DESC",
                "PriceAsc" => "ORDER BY P.Price ASC",
                "PriceDesc" => "ORDER BY P.Price DESC",
                _ => "ORDER BY P.Name ASC"
            };

            string query = $@"
        SELECT P.Id, P.Name, P.Price, P.Description, P.fk_category_id, P.Quantity, P.Image, M.Color, M.FinishType, M.Coverage
        FROM Product P
        INNER JOIN Makeup M ON P.Id = M.fk_id
        WHERE P.Type = 'Makeup'
        {orderByClause}
        OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";

            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // Add pagination parameters
                        command.Parameters.AddWithValue("@Offset", (pageNumber - 1) * pageSize);
                        command.Parameters.AddWithValue("@PageSize", pageSize);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int id = reader.GetInt32(0);
                                string name = reader.GetString(1);
                                decimal price = reader.GetDecimal(2);
                                string description = reader.GetString(3);
                                int categoryId = reader.GetInt32(4);
                                int quantity = reader.GetInt32(5);
                                byte[] image = (byte[])reader["Image"];
                                string color = reader.GetString(7);
                                FinishType finishType = Enum.Parse<FinishType>(reader.GetString(8));
                                Coverage coverage = Enum.Parse<Coverage>(reader.GetString(9));

                                Category category = new CategoryDAO().GetCategoryById(categoryId);

                                Makeup makeup = new Makeup(id, name, price, description, category, quantity, "Makeup", color, finishType, coverage, image);
                                makeupProducts.Add(makeup);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching makeup products. Details: {ex.Message}", ex);
            }

            return makeupProducts;
        }
        public List<Product> GetAllProductsPaginated(int pageNumber, int pageSize)
        {
            List<Product> products = new List<Product>();
            string query = @"
        SELECT Id, Name, Price, Description, fk_category_id, Quantity, Type, Image 
        FROM Product
        ORDER BY Name 
        OFFSET @Offset ROWS 
        FETCH NEXT @PageSize ROWS ONLY";

            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {

                        command.Parameters.AddWithValue("@Offset", (pageNumber - 1) * pageSize);
                        command.Parameters.AddWithValue("@PageSize", pageSize);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int id = reader.GetInt32(0);
                                string name = reader.GetString(1);
                                decimal price = reader.GetDecimal(2);
                                string description = reader.GetString(3);
                                int categoryId = reader.GetInt32(4);
                                int quantity = reader.GetInt32(5);
                                string type = reader.GetString(6);
                                byte[] image = (byte[])reader["Image"];

                                
                                Category category = new CategoryDAO().GetCategoryById(categoryId);

                                if (type == "Makeup")
                                {
                                    Makeup makeup = GetMakeupById(id, name, price, description, category, quantity, image);
                                    if (makeup != null)
                                    {
                                        products.Add(makeup);
                                    }
                                }
                                else if (type == "Skincare")
                                {
                                    Skincare skincare = GetSkincareById(id, name, price, description, category, quantity, image);
                                    if (skincare != null)
                                    {
                                        products.Add(skincare);
                                    }
                                }
                                else
                                {
                                    products.Add(new Product(id, name, price, description, category, quantity, type, image));
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching paginated products. Details: {ex.Message}", ex);
            }

            return products;
        }


        //public List<Skincare> GetAllSkincareProducts()
        //{
        //    List<Skincare> skincareProducts = new List<Skincare>();

        //    string query = "SELECT P.Id, P.Name, P.Price, P.Description, P.fk_category_id, P.Quantity, P.Image, S.SkinType, S.HowToUse " +
        //                   "FROM Product P " +
        //                   "INNER JOIN Skincare S ON P.Id = S.fk_id " +
        //                   "WHERE P.Type = 'Skincare'";
        //    try
        //    {
        //        using (SqlConnection connection = GetConnection())
        //        {
        //            connection.Open();
        //            using (SqlCommand command = new SqlCommand(query, connection))
        //            {
        //                using (SqlDataReader reader = command.ExecuteReader())
        //                {
        //                    while (reader.Read())
        //                    {
        //                        int id = reader.GetInt32(0);
        //                        string name = reader.GetString(1);
        //                        decimal price = reader.GetDecimal(2);
        //                        string description = reader.GetString(3);
        //                        int categoryId = reader.GetInt32(4);
        //                        int quantity = reader.GetInt32(5);
        //                        byte[] image = (byte[])reader["Image"];
        //                        SkinType skinType = Enum.Parse<SkinType>(reader.GetString(7));
        //                        string howToUse = reader.GetString(8);

        //                        Category category = new CategoryDAO().GetCategoryById(categoryId);

        //                        Skincare skincare = new Skincare(id, name, price, description, category, quantity, "Skincare", skinType, howToUse, image);
        //                        skincareProducts.Add(skincare);
        //                    }
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception($"Error fetching skincare products. Details: {ex.Message}", ex);
        //    }
        //    return skincareProducts;
        //}


        public List<Skincare> GetAllSkincareProducts(int pageNumber, int pageSize, string sortBy)
        {
            List<Skincare> skincareProducts = new List<Skincare>();

            string orderByClause = sortBy switch
            {
                "NameAsc" => "ORDER BY P.Name ASC",
                "NameDesc" => "ORDER BY P.Name DESC",
                "PriceAsc" => "ORDER BY P.Price ASC",
                "PriceDesc" => "ORDER BY P.Price DESC",
                _ => "ORDER BY P.Name ASC"
            };

            string query = $@"
    SELECT P.Id, P.Name, P.Price, P.Description, P.fk_category_id, P.Quantity, P.Image, S.SkinType, S.HowToUse
    FROM Product P
    INNER JOIN Skincare S ON P.Id = S.fk_id
    WHERE P.Type = 'Skincare'
    {orderByClause}
    OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";

            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // Add pagination parameters
                        command.Parameters.AddWithValue("@Offset", (pageNumber - 1) * pageSize);
                        command.Parameters.AddWithValue("@PageSize", pageSize);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int id = reader.GetInt32(0);
                                string name = reader.GetString(1);
                                decimal price = reader.GetDecimal(2);
                                string description = reader.GetString(3);
                                int categoryId = reader.GetInt32(4);
                                int quantity = reader.GetInt32(5);
                                byte[] image = (byte[])reader["Image"];
                                SkinType skinType = Enum.Parse<SkinType>(reader.GetString(7));
                                string howToUse = reader.GetString(8);

                                Category category = new CategoryDAO().GetCategoryById(categoryId);

                                Skincare skincare = new Skincare(id, name, price, description, category, quantity, "Skincare", skinType, howToUse, image);
                                skincareProducts.Add(skincare);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching skincare products. Details: {ex.Message}", ex);
            }

            return skincareProducts;
        }



        // Get products by category (for personalized recommendations)
//        public List<Product> GetProductsByCategory(string categoryName, int maxProducts)
//        {
//            List<Product> products = new List<Product>();

//            // Ensure categoryName is not null or empty before passing it to the query
//            if (string.IsNullOrEmpty(categoryName))
//            {
//                throw new ArgumentException("Category name cannot be null or empty", nameof(categoryName));
//            }

//            string query = @"
//SELECT 
//    p.id, 
//    p.name, 
//    p.price, 
//    p.description, 
//    c.name AS category_name, 
//    p.quantity, 
//    p.type, 
//    p.image, 
//    p.fk_category_id
//FROM 
//    Product p
//JOIN 
//    Category c 
//ON 
//    p.fk_category_id = c.id
//WHERE 
//    c.name = @CategoryName
//ORDER BY 
//    p.name;"; 

//            try
//            {
//                using (SqlConnection connection = GetConnection())
//                {
//                    connection.Open();
//                    using (SqlCommand command = new SqlCommand(query, connection))
//                    {
//                        command.Parameters.AddWithValue("@CategoryName", categoryName);

//                        using (SqlDataReader reader = command.ExecuteReader())
//                        {
//                            while (reader.Read() && products.Count < maxProducts)
//                            {
//                                int productId = reader.GetInt32(0);
//                                string productName = reader.GetString(1);
//                                decimal productPrice = reader.GetDecimal(2);
//                                string productDescription = reader.IsDBNull(3) ? null : reader.GetString(3);
//                                string productCategory = reader.GetString(4);
//                                int productQuantity = reader.GetInt32(5);
//                                string productType = reader.IsDBNull(6) ? null : reader.GetString(6);  // Fetch product type
//                                byte[] productImage = reader["image"] as byte[];

//                                // Create a Category object with the correct category name
//                                Category category = new Category(reader.GetInt32(8), productCategory, "");  // Correctly fetch fk_category_id and assign

//                                // Create the Product object, including the type
//                                Product product = new Product(productId, productName, productPrice, productDescription, category, productQuantity, productType, productImage);

//                                // Add the product to the list
//                                products.Add(product);
//                            }
//                        }
//                    }
//                }
//            }
//            catch (SqlException ex)
//            {
//                throw new Exception("Error while retrieving products by category from the database.", ex);
//            }

//            return products;
//        }
        public List<Product> GetProductsByCategory(int categoryId, int limit)
        {
            var products = new List<Product>();

            string query = @"
        SELECT TOP (@Limit) id, name, price, description, fk_category_id, quantity, type, image
        FROM Product
        WHERE fk_category_id = @CategoryId
        ORDER BY NEWID()"; 

            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@CategoryId", categoryId);
                        command.Parameters.AddWithValue("@Limit", limit);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                products.Add(new Product(
                                    reader.GetInt32(0),
                                    reader.GetString(1),
                                    reader.GetDecimal(2),
                                    reader.GetString(3),
                                    new Category(reader.GetInt32(4), "", ""),
                                    reader.GetInt32(5),
                                    reader.GetString(6),
                                    reader["image"] as byte[]));
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error while retrieving products by category.", ex);
            }

            return products;
        }

        public Dictionary<int, int> GetCategoryPurchaseCountByUserId(int userId)
        {
            var categoryCounts = new Dictionary<int, int>();

            string query = @"
        SELECT p.fk_category_id, SUM(oi.quantity) AS TotalQuantity
        FROM OrderItem oi
        INNER JOIN Product p ON oi.fk_product_id = p.id
        INNER JOIN [Order] o ON oi.fk_order_id = o.id
        WHERE o.fk_user_id = @UserId AND o.status != 'Cart'
        GROUP BY p.fk_category_id
        ORDER BY TotalQuantity DESC";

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
                                int categoryId = reader.GetInt32(0);
                                int totalQuantity = reader.GetInt32(1);
                                categoryCounts[categoryId] = totalQuantity;
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error while fetching category purchase counts.", ex);
            }

            return categoryCounts;
        }

        public List<Product> GetMostSoldProducts()
        {
            List<Product> products = new List<Product>();

            string query = @"
        SELECT TOP 8 p.id, p.name, p.price, p.description, p.fk_category_id, p.quantity, p.type, p.image
        FROM Product p
        INNER JOIN OrderItem oi ON p.id = oi.fk_product_id  
        GROUP BY p.id, p.name, p.price, p.description, p.fk_category_id, p.quantity, p.type, p.image
        ORDER BY SUM(oi.quantity) DESC"; 

            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // Execute the query
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                // Retrieve product fields from the reader
                                int productId = reader.GetInt32(0);
                                string productName = reader.GetString(1);
                                decimal productPrice = reader.GetDecimal(2);
                                string productDescription = reader.GetString(3);
                                int productCategoryId = reader.GetInt32(4); // fk_category_id
                                int productQuantity = reader.GetInt32(5);
                                string productType = reader.GetString(6);
                                byte[] productImage = reader["image"] as byte[]; // Handle potential null values for image

                                // Retrieve Category object by id
                                Category category = new Category(productCategoryId, "", ""); // You can modify to fetch full category info if needed

                                // Create the product object using the constructor
                                products.Add(new Product(productId, productName, productPrice, productDescription, category, productQuantity, productType, productImage));
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error while retrieving most sold products from the database.", ex);
            }

            return products;
        }
        public int GetTotalMakeupProductsCount()
        {
            string query = "SELECT COUNT(*) FROM Product P INNER JOIN Makeup M ON P.Id = M.fk_id WHERE P.Type = 'Makeup'";

            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        return (int)command.ExecuteScalar(); 
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error counting makeup products. Details: {ex.Message}", ex);
            }
        }

        public int GetTotalSkincareProductsCount()
        {
            string query = "SELECT COUNT(*) FROM Product P INNER JOIN Skincare S ON P.Id = S.fk_id WHERE P.Type = 'Skincare'";

            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        return (int)command.ExecuteScalar();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error counting skincare products. Details: {ex.Message}", ex);
            }
        }
        public int GetTotalProductsCount()
        {
            string query = "SELECT COUNT(*) FROM Product";

            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        return (int)command.ExecuteScalar();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error counting products. Details: {ex.Message}", ex);
            }
        }

    }
}
