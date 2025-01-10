using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Entity;

namespace DataAcceessLayer
{
    public class CategoryDAO : DatabaseConnection, ICategoryDAO
    {
        public void AddCategory(Category category)
        {
            string query = "INSERT INTO Category (Name, Type) VALUES (@Name, @Type)";

            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Name", category.Name);
                        command.Parameters.AddWithValue("@Type", category.Type);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error while adding a category to the database.", ex);
            }
        }

        public void UpdateCategory(Category category)
        {
            string query = "UPDATE Category SET Name = @Name, Type = @Type WHERE Id = @Id";

            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", category.Id);
                        command.Parameters.AddWithValue("@Name", category.Name);
                        command.Parameters.AddWithValue("@Type", category.Type);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error while updating the category in the database.", ex);
            }
        }

        public void DeleteCategory(int categoryId)
        {
            string checkQuery = "SELECT COUNT(*) FROM Product WHERE fk_category_id = @CategoryId";

            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand checkCommand = new SqlCommand(checkQuery, connection))
                    {
                        checkCommand.Parameters.AddWithValue("@CategoryId", categoryId);

                        int productCount = (int)checkCommand.ExecuteScalar();

                        if (productCount > 0)
                        {
                            throw new Exception("Cannot delete category because it is associated with products.");
                        }

                        string query = "DELETE FROM Category WHERE Id = @Id";

                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@Id", categoryId);
                            command.ExecuteNonQuery();
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error while deleting the category from the database.", ex);
            }
        }
        public List<Category> GetAllCategories()
        {
            List<Category> categories = new List<Category>();
            string query = "SELECT Id, Name, Type FROM Category";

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
                                Category category = new Category(
                                    reader.GetInt32(0),  // Id
                                    reader.GetString(1), // Name
                                    reader.GetString(2)  // Type
                                );
                                categories.Add(category);
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error while retrieving categories from the database.", ex);
            }

            return categories;
        }
        public Category GetCategoryById(int categoryId)
        {
            string query = "SELECT Id, Name, Type FROM Category WHERE Id = @Id";

            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", categoryId);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new Category(
                                    reader.GetInt32(0),   // Id
                                    reader.GetString(1),  // Name
                                    reader.GetString(2)   // Type
                                );
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error while retrieving the category by ID from the database.", ex);
            }

            return null;
        }
        public List<Category> GetCategoriesByType(string type)
        {
            List<Category> categories = new List<Category>();
            string query = "SELECT Id, Name, Type FROM Category WHERE Type = @Type";

            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Type", type);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Category category = new Category(
                                    reader.GetInt32(0),  // Id
                                    reader.GetString(1), // Name
                                    reader.GetString(2)  // Type
                                );
                                categories.Add(category);
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error while retrieving categories by type from the database.", ex);
            }

            return categories;
        }
    }
}
