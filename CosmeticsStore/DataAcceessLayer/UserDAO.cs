using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Entity;

namespace DataAcceessLayer
{
    public class UserDAO : DatabaseConnection, IUserDAO
    {
        public void AddUser(UserEntity user)
        {
            string query = "INSERT INTO [User] (first_name, last_name, phone_number, email, password_hash, password_salt, address, user_role) " +
                   "VALUES (@FirstName, @LastName, @PhoneNumber, @Email, @PasswordHash, @PasswordSalt, @Address, @UserRole)";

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
                    command.Parameters.AddWithValue("@UserRole", (int)user.UserRole);
                    command.ExecuteNonQuery();
                }
            }
        }

        public void UpdateUser(UserEntity user)
        {
            string query = "UPDATE [User] SET first_name = @FirstName, last_name = @LastName, phone_number = @PhoneNumber, " +
                           "email = @Email, password_hash = @PasswordHash, password_salt = @PasswordSalt, address = @Address, " +
                           "user_role = @UserRole WHERE id = @Id";

            using (SqlConnection connection = GetConnection())
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", user.Id);
                    command.Parameters.AddWithValue("@FirstName", user.FirstName);
                    command.Parameters.AddWithValue("@LastName", user.LastName);
                    command.Parameters.AddWithValue("@PhoneNumber", user.PhoneNumber);
                    command.Parameters.AddWithValue("@Email", user.Email);
                    command.Parameters.AddWithValue("@PasswordHash", user.Password);
                    string saltString = Convert.ToBase64String(user.PasswordSalt);
                    command.Parameters.AddWithValue("@PasswordSalt", saltString);
                    command.Parameters.AddWithValue("@Address", user.Address);
                    command.Parameters.AddWithValue("@UserRole", (int)user.UserRole);
                    command.ExecuteNonQuery();
                }
            }
        }

        public List<UserEntity> GetAllUsers()
        {
            List<UserEntity> users = new List<UserEntity>();
            string query = "SELECT id, first_name, last_name, phone_number, email, password_hash, password_salt, address, user_role FROM [User]";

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
                                reader.GetInt32(0),                 
                                reader.GetString(1),                
                                reader.GetString(2),                
                                reader.GetString(3),                
                                reader.GetString(4),                
                                reader.GetString(5),                
                                Convert.FromBase64String(reader.GetString(6)), 
                                reader.GetString(7),                
                                (UserRole)reader.GetInt32(8)       
                            );

                            users.Add(user);
                        }
                    }
                }
            }

            return users;

        }

        public UserEntity GetUserByEmail(string email)
        {
            UserEntity user = null;
            string query = "SELECT id, first_name, last_name, phone_number, email, password_hash, password_salt, address, user_role " +
                           "FROM [User] WHERE email = @Email";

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
                            // Create a new UserEntity using the constructor
                            user = new UserEntity(
                                reader.GetInt32(0),                 // Id
                                reader.GetString(1),                // FirstName
                                reader.GetString(2),                // LastName
                                reader.GetString(3),                // PhoneNumber
                                reader.GetString(4),                // Email
                                reader.GetString(5),                // Password
                                Convert.FromBase64String(reader.GetString(6)), // PasswordSalt
                                reader.GetString(7),                // Address
                                (UserRole)reader.GetInt32(8)       // UserRole
                            );
                        }
                    }
                }
            }

            return user;
        }
    }
}
