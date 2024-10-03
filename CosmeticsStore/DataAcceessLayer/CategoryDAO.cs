using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entity;

namespace DataAcceessLayer
{
    public class CategoryDAO : DatabaseConnection, ICategoryDAO
    {
        public void AddCategory(Category category)
        {
            string query = "INSERT INTO Category (Name) VALUES (@Name)";

            using (SqlConnection connection = GetConnection())
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Name", category.Name);
                    command.ExecuteNonQuery();
                }
            }
        }

        public void UpdateCategory(Category category)
        {
            string query = "UPDATE Category SET Name = @Name WHERE Id = @Id";

            using (SqlConnection connection = GetConnection())
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", category.Id);
                    command.Parameters.AddWithValue("@Name", category.Name);
                    command.ExecuteNonQuery();
                }
            }
        }
        public void DeleteCategory(int categoryId)
        {
            string query = "DELETE FROM Category WHERE Id = @Id";

            using (SqlConnection connection = GetConnection())
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", categoryId);
                    command.ExecuteNonQuery();
                }
            }
        }
        public List<Category> GetAllCategories()
        {
            List<Category> categories = new List<Category>();
            string query = "SELECT Id, Name FROM Category";

            using (SqlConnection connection = GetConnection())
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            // Use the constructor to initialize Category
                            Category category = new Category(reader.GetInt32(0), reader.GetString(1));
                            categories.Add(category);
                        }
                    }
                }
            }

            return categories;
        }


    }
}
