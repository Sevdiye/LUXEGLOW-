using DataAcceessLayer;
//using DataAccessLayer;
using Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Manager
{
    public class UserManager
    {
        private IUserDAO userDAO;

        public UserManager(IUserDAO user)
        {
            this.userDAO = user;
        }
        public void AddUser(UserEntity user)
        {
            this.userDAO.AddUser(user);
        }
        public void CreateCustomer(string firstName, string lastName, string phoneNumber, string email, string plainPassword, string address, UserRole userRole)
        {
            byte[] salt = UserEntity.GenerateSalt();
            string hashedPassword = UserEntity.HashPassword(plainPassword, salt);

            UserEntity newUser = new UserEntity(
                id: 0,
                firstName: firstName,
                lastName: lastName,
                phoneNumber: phoneNumber,
                email: email,
                password: hashedPassword,
                passwordSalt: salt,
                address: address,
                userRole: userRole
            );
            this.AddUser(newUser);
        }
        public void UpdateUser(UserEntity user)
        {
            this.userDAO.UpdateUser(user);
        }
        public UserEntity FindUser(string emailAddress, string password)
        {
            UserEntity userEntity = userDAO.GetUserByEmail(emailAddress);
            if (userEntity == null)
            {
                return null;
            }


            if (userEntity.IsPassCorrect(password))
            {
                return userEntity; 
            }
            return null;

        }
        public List<UserEntity> GetAllUsers()
        {
            return this.userDAO.GetAllUsers();
        }
        public UserEntity GetUserById(int id)
        {
            return this.userDAO.GetUserById(id);
        }
        public UserEntity GetUserByEmail(string email)
        {
            return this.userDAO.GetUserByEmail(email);
        }
        public string GetEmailByOrderId(int orderId)
        {
            return this.userDAO.GetEmailByOrderId(orderId);
        }
        public void DeleteUser(int userId)
        {
            this.userDAO.DeleteUser(userId);
        }
    }
}
