using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Entity;

namespace DataAcceessLayer
{
    public class UserDAO : DatabaseConnection, IUserDAO
    {
        public void AddUser(User user)
        {
            string query = "INSERT INTO User (FirstName, LastName, PhoneNumber, Email, Password, PasswordSalt, Address, UserRole) " +
                           "VALUES (@FirstName, @LastName, @PhoneNumber, @Email, @Password, @PasswordSalt, @Address, @UserRole)";

            using (SqlConnection connection = GetConnection())
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@FirstName", user.FirstName);
                    command.Parameters.AddWithValue("@LastName", user.LastName);
                    command.Parameters.AddWithValue("@PhoneNumber", user.PhoneNumber);
                    command.Parameters.AddWithValue("@Email", user.Email);
                    command.Parameters.AddWithValue("@Password", user.Password);
                    string saltString = Convert.ToBase64String(user.PasswordSalt);
                    command.Parameters.AddWithValue("@PasswordSalt", saltString);
                    command.Parameters.AddWithValue("@Address", user.Address);
                    command.Parameters.AddWithValue("@UserRole", (int)user.UserRole);
                    command.ExecuteNonQuery();
                }
            }
        }

        public void UpdateUser(User user)
        {
            string query = "UPDATE User SET FirstName = @FirstName, LastName = @LastName, PhoneNumber = @PhoneNumber, " +
                           "Email = @Email, Password = @Password, PasswordSalt = @PasswordSalt, Address = @Address, UserRole = @UserRole " +
                           "WHERE Id = @Id";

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
                    command.Parameters.AddWithValue("@Password", user.Password);
                    command.Parameters.AddWithValue("@PasswordSalt", user.PasswordSalt);
                    command.Parameters.AddWithValue("@Address", user.Address);
                    command.Parameters.AddWithValue("@UserRole", (int)user.UserRole);

                    command.ExecuteNonQuery();
                }
            }
        }






        public List<User> GetAllUsers()
        {
            List<User> users = new List<User>();
            string query = "SELECT Id, FirstName, LastName, PhoneNumber, Email, Password, PasswordSalt, Address, UserRole FROM User";

            using (SqlConnection connection = GetConnection())
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            User user = new User(
                                id: reader.GetInt32(0),
                                firstName: reader.GetString(1),
                                lastName: reader.GetString(2),
                                phoneNumber: reader.GetString(3),
                                email: reader.GetString(4),
                                password: reader.GetString(5),
                                passwordSalt: Convert.FromBase64String(reader["PasswordSalt"].ToString()),
                                address: reader.GetString(7),
                                userRole: (UserRole)reader.GetInt32(8)
                            );

                            users.Add(user);
                        }
                    }
                }
            }

            return users;
        }
    }
}
