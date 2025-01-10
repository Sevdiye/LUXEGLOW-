using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Entity;

namespace DataAcceessLayer
{
    public class UserDAO : DatabaseConnection, IUserDAO
    {
        public bool IsEmailInUse(string email)
        {
            string query = "SELECT COUNT(*) FROM [User] WHERE email = @Email";
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Email", email);
                        int count = (int)command.ExecuteScalar();
                        return count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error checking email existence in the database", ex);
            }
        }

        public void AddUser(UserEntity user)
        {
            if (IsEmailInUse(user.Email))
            {
                throw new Exception("The email is already in use by another user");
            }

            string query = "INSERT INTO [User] (first_name, last_name, phone_number, email, password_hash, password_salt, address, user_role) " +
                           "VALUES (@FirstName, @LastName, @PhoneNumber, @Email, @PasswordHash, @PasswordSalt, @Address, @UserRole)";

            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@FirstName", user.FirstName);
                        command.Parameters.AddWithValue("@LastName", user.LastName);
                        command.Parameters.AddWithValue("@PhoneNumber", user.PhoneNumber);
                        command.Parameters.AddWithValue("@Email", user.Email);
                        command.Parameters.AddWithValue("@PasswordHash", user.Password);
                        string saltString = Convert.ToBase64String(user.PasswordSalt);
                        command.Parameters.AddWithValue("@PasswordSalt", saltString);
                        command.Parameters.AddWithValue("@Address", user.Address);
                        command.Parameters.AddWithValue("@UserRole", user.UserRole.ToString());

                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error adding user to the database.", ex);
            }
        }
        public void UpdateUser(UserEntity user)
        {
            string query = "UPDATE [User] SET first_name = @FirstName, last_name = @LastName, " +
                           "phone_number = @PhoneNumber, email = @Email, password_hash = @PasswordHash, " +
                           "password_salt = @PasswordSalt, address = @Address, user_role = @UserRole " +
                           "WHERE id = @Id";

            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@FirstName", user.FirstName);
                        command.Parameters.AddWithValue("@LastName", user.LastName);
                        command.Parameters.AddWithValue("@PhoneNumber", user.PhoneNumber);
                        command.Parameters.AddWithValue("@Email", user.Email);
                        command.Parameters.AddWithValue("@PasswordHash", user.Password);
                        string saltString = Convert.ToBase64String(user.PasswordSalt);
                        command.Parameters.AddWithValue("@PasswordSalt", saltString);
                        command.Parameters.AddWithValue("@Address", user.Address);
                        command.Parameters.AddWithValue("@UserRole", user.UserRole.ToString());
                        command.Parameters.AddWithValue("@Id", user.Id);

                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error updating user in the database.", ex);
            }
        }
        public List<UserEntity> GetAllUsers()
        {
            List<UserEntity> users = new List<UserEntity>();
            string query = "SELECT id, first_name, last_name, phone_number, email, password_hash, password_salt, address, user_role FROM [User]";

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
                                UserEntity user = new UserEntity(
                                    reader.GetInt32(0),                                  // Id
                                    reader.GetString(1),                                 // FirstName
                                    reader.GetString(2),                                 // LastName
                                    reader.GetString(3),                                 // PhoneNumber
                                    reader.GetString(4),                                 // Email
                                    reader.GetString(5),                                 // Password
                                    Convert.FromBase64String(reader.GetString(6)),      // PasswordSalt
                                    reader.GetString(7),                                 // Address
                                    Enum.Parse<UserRole>(reader.GetString(8))           // UserRole
                                );

                                users.Add(user);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving users from the database.", ex);
            }

            return users;
        }

        public UserEntity GetUserByEmail(string email)
        {
            UserEntity user = null;
            string query = "SELECT id, first_name, last_name, phone_number, email, password_hash, password_salt, address, user_role " +
                           "FROM [User] WHERE email = @Email";

            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Email", email);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                user = new UserEntity(
                                    reader.GetInt32(0),                                  // Id
                                    reader.GetString(1),                                 // FirstName
                                    reader.GetString(2),                                 // LastName
                                    reader.GetString(3),                                 // PhoneNumber
                                    reader.GetString(4),                                 // Email
                                    reader.GetString(5),                                 // Password
                                    Convert.FromBase64String(reader.GetString(6)),      // PasswordSalt
                                    reader.GetString(7),                                 // Address
                                    Enum.Parse<UserRole>(reader.GetString(8))           // UserRole
                                );
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving user by email from the database.", ex);
            }

            return user;
        }

        public UserEntity GetUserById(int id)
        {
            UserEntity user = null;
            string query = "SELECT id, first_name, last_name, phone_number, email, password_hash, password_salt, address, user_role " +
                           "FROM [User] WHERE id = @Id";

            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", id);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                user = new UserEntity(
                                    reader.GetInt32(0),                                  // Id
                                    reader.GetString(1),                                 // FirstName
                                    reader.GetString(2),                                 // LastName
                                    reader.GetString(3),                                 // PhoneNumber
                                    reader.GetString(4),                                 // Email
                                    reader.GetString(5),                                 // Password
                                    Convert.FromBase64String(reader.GetString(6)),      // PasswordSalt
                                    reader.GetString(7),                                 // Address
                                    Enum.Parse<UserRole>(reader.GetString(8))           // UserRole
                                );
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving user by ID from the database.", ex);
            }

            return user;
        }
        public string GetEmailByOrderId(int orderId)
        {
            string email = null;
            string query = @"
            SELECT u.email
            FROM [dbo].[User] u
            INNER JOIN [dbo].[Order] o ON o.fk_user_id = u.id
            WHERE o.id = @OrderId";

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
                                email = reader["email"].ToString();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving user email for the given order ID.", ex);
            }

            return email;
        }
        public void DeleteUser(int userId)
        {
            try
            {
                string query = "DELETE FROM [User] WHERE id = @Id";

                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", userId);
                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected == 0)
                        {
                            throw new Exception("User not found or already deleted.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error deleting user from the database.", ex);
            }
        }

    }
}

