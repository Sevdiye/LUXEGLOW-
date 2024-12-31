using System;
using System.Collections.Generic;
using DataAcceessLayer;
using Entity;

namespace UnitTest
{
    public class FakeUserDAO : IUserDAO
    {
        private readonly List<UserEntity> _users;

        public FakeUserDAO()
        {
            _users = new List<UserEntity>();
        }

        public bool IsEmailInUse(string email)
        {
            return _users.Exists(user => user.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
        }

        public void AddUser(UserEntity user)
        {
            if (IsEmailInUse(user.Email))
            {
                throw new Exception("The email is already in use by another user.");
            }

            _users.Add(user);
        }

        public void UpdateUser(UserEntity user)
        {
            UserEntity existingUser = GetUserById(user.Id);
            if (existingUser == null)
            {
                throw new Exception("User not found.");
            }

            //existingUser.FirstName = user.FirstName;
            //existingUser.LastName = user.LastName;
            //existingUser.PhoneNumber = user.PhoneNumber;
            //existingUser.Email = user.Email;
            //existingUser.Password = user.Password;
            //existingUser.PasswordSalt = user.PasswordSalt;
            //existingUser.Address = user.Address;
            //existingUser.UserRole = user.UserRole;
        }

        public List<UserEntity> GetAllUsers()
        {
            return new List<UserEntity>(_users);
        }

        public UserEntity GetUserByEmail(string email)
        {
            return _users.Find(user => user.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
        }

        public UserEntity GetUserById(int id)
        {
            return _users.Find(user => user.Id == id);
        }
    }
}
