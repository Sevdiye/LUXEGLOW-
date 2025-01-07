using System;
using System.Collections.Generic;
using System.Linq;
using DataAcceessLayer;
using Entity;

namespace UnitTest
{
    public class FakeUserDAO : IUserDAO
    {
        private List<UserEntity> users;

        public FakeUserDAO()
        {
            users = new List<UserEntity>
            {
                new UserEntity(1, "John", "Doe", "1234567890", "john.doe@example.com", "ef92b778bafe771e89245b29ecbf3c7b5e575e5c4fffb0fc3fbbc53a2006f941", new byte[] { 1, 2, 3 }, "123 Main St", UserRole.Customer),
                new UserEntity(2, "Jane", "Smith", "0987654321", "jane.smith@example.com", "ef92b778bafe788889245b29ecbf3c7b5e575e5c4fffb0fc3fbbc53a2006f941", new byte[] { 4, 5, 6 }, "456 Elm St", UserRole.Customer),
                new UserEntity(3, "Alice", "Johnson", "1122334455", "alice.johnson@example.com", "3292b778bafe771e89245b29ecbf3c7b5e575e5c4fffb0fc3fbbc53a2006f941", new byte[] { 7, 8, 9 }, "789 Oak St", UserRole.Customer),
                new UserEntity(4, "Bob", "Williams", "6677889900", "bob.williams@example.com", "7892b778bafe771e89245b29ecbf3c7b5e575e5c4fffb0fc3fbbc53a2006f941", new byte[] { 10, 11, 12 }, "321 Pine St", UserRole.Customer)
            };
        }

        public bool IsEmailInUse(string email)
        {
            return users.Any(user => user.Email == email);
        }

        public void AddUser(UserEntity user)
        {
            if (IsEmailInUse(user.Email))
            {
                throw new Exception("The email is already in use by another user");
            }
            users.Add(user);
        }

        public void UpdateUser(UserEntity user)
        {
            UserEntity existingUser = users.FirstOrDefault(u => u.Id == user.Id);
            if (existingUser == null)
            {
                throw new Exception("User not found.");
            }


            UserEntity updatedUser = existingUser.Update(
                firstName: user.FirstName,
                lastName: user.LastName,
                phoneNumber: user.PhoneNumber,
                email: user.Email,
                password: user.Password,
                passwordSalt: user.PasswordSalt,
                address: user.Address,
                userRole: user.UserRole
            );

            int index = users.IndexOf(existingUser);
            if (index >= 0)
            {
                users[index] = updatedUser;
            }
        }
        public List<UserEntity> GetAllUsers()
        {
            return users.ToList();
        }

        public UserEntity GetUserByEmail(string email)
        {
            return users.FirstOrDefault(u => u.Email == email);
        }

        public UserEntity GetUserById(int id)
        {
            return users.FirstOrDefault(u => u.Id == id);
        }

        public string GetEmailByOrderId(int orderId)
        {
            
            throw new NotImplementedException("");
        }
    }
}
