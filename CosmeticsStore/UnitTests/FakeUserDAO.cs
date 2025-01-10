using System;
using System.Collections.Generic;
using System.Linq;
using DataAcceessLayer;
using Entity;

namespace UnitTest
{
    public class FakeUserDAO : IUserDAO
    {
        private List<UserEntity> _users;
        private List<Order> _orders;

        public FakeUserDAO()
        {

            _users = new List<UserEntity>
            {
                new UserEntity(1, "John", "Doe", "123456789", "john.doe@outlook.com", "hashedPass1", new byte[32], "123 Main St", UserRole.Customer),
                new UserEntity(2, "Jane", "Smith", "987654321", "jane.smith@outlook.com", "hashedPass2", new byte[32], "456 Main St", UserRole.Admin)
            };

            _orders = new List<Order>
            {
                new Order(1, _users[0], DateTime.Now, 100m, OrderStatus.Pending, "123 Main St", new List<OrderItem>()),
                new Order(2, _users[1], DateTime.Now, 50m, OrderStatus.Pending, "456 Main St", new List<OrderItem>())
            };
        }

        public bool IsEmailInUse(string email)
        {
            return _users.Exists(u => u.Email == email);
        }

        public void AddUser(UserEntity user)
        {
            if (IsEmailInUse(user.Email))
            {
                throw new Exception("The email is already in use by another user");
            }

            _users.Add(user);
        }

        public void UpdateUser(UserEntity user)
        {
            var existingUser = _users.FirstOrDefault(u => u.Id == user.Id);
            if (existingUser != null)
            {
                var index = _users.IndexOf(existingUser);
                _users[index] = user;
            }
        }

        public List<UserEntity> GetAllUsers()
        {
            return _users;
        }

        public UserEntity GetUserByEmail(string email)
        {
            return _users.Find(u => u.Email == email);
        }

        public UserEntity GetUserById(int id)
        {
            return _users.Find(u => u.Id == id);
        }
        public string GetEmailByOrderId(int orderId)
        {
            var order = _orders.FirstOrDefault(o => o.Id == orderId);

            return order.User.Email;

        }
        public void DeleteUser(int userId)
        {
            var userToDelete = _users.FirstOrDefault(u => u.Id == userId);
            if (userToDelete != null)
            {
                _users.Remove(userToDelete);
            }
            else
            {
                throw new Exception("User not found.");
            }
        }
    }
}
