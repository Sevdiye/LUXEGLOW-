using Microsoft.VisualStudio.TestTools.UnitTesting;
using UnitTest;
using Entity;
using System;
using System.Collections.Generic;
using Manager;

namespace UnitTests
{
    [TestClass]
    public class UserManagerTests
    {
        private FakeUserDAO fakeUserDAO;
        private UserManager userManager;

        [TestInitialize]
        public void Setup()
        {
            fakeUserDAO = new FakeUserDAO();
            userManager = new UserManager(fakeUserDAO);
        }

        [TestMethod]
        public void TestIsEmailInUse_ExistingEmail_ReturnsTrue()
        {
            // Arrange
            string email = "jane.smith@outlook.com";

            // Act
            bool result = fakeUserDAO.IsEmailInUse(email);

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void TestIsEmailInUse_NonExistingEmail_ReturnsFalse()
        {
            // Arrange
            string email = "nonexistent.email@example.com";

            // Act
            bool result = fakeUserDAO.IsEmailInUse(email);

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void TestAddUser_ValidUser_AddsUserSuccessfully()
        {
            // Arrange
            var newUser = new UserEntity(6, "Frank", "Miller", "555-8888", "frank.miller@outlook.com", "hashedPass6", new byte[32], "321 Pine St", UserRole.Customer);

            // Act
            userManager.AddUser(newUser);
            UserEntity addedUser = fakeUserDAO.GetUserById(6);

            // Assert
            Assert.IsNotNull(addedUser);
            Assert.AreEqual("frank.miller@outlook.com", addedUser.Email);
        }

        [TestMethod]
        [ExpectedException(typeof(Exception), "The email is already in use by another user")]
        public void TestAddUser_EmailAlreadyInUse_ThrowsException()
        {
            // Arrange
            UserEntity newUser = new UserEntity(7, "George", "White", "555119999", "jane.smith@outlook.com", "hashedPass7", new byte[32], "654 Oak St", UserRole.Customer);

            // Act
            userManager.AddUser(newUser); 
        }

        [TestMethod]
        public void TestUpdateUser_ValidUser_UpdatesUserSuccessfully()
        {
            // Arrange
            UserEntity updatedUser = new UserEntity(
                2,  
                "John", 
                "Johnson", 
                "0665999234", 
                "jane.smith@outlook.com",
                "newHashedPassword", 
                new byte[32], 
                "123 Updated St", 
                UserRole.Customer 
            );

            // Act
            userManager.UpdateUser(updatedUser);  

            // Assert
            UserEntity user = fakeUserDAO.GetUserById(2);  
            Assert.IsNotNull(user); 
            Assert.AreEqual("John", user.FirstName); 
            Assert.AreEqual("Johnson", user.LastName); 
            Assert.AreEqual("0665999234", user.PhoneNumber); 
            Assert.AreEqual("123 Updated St", user.Address); 
        }


        [TestMethod]
        public void TestGetAllUsers_ReturnsAllUsers()
        {
            // Act
            List<UserEntity> users = userManager.GetAllUsers();

            // Assert
            Assert.AreEqual(2, users.Count); 
        }

        [TestMethod]
        public void TestGetUserByEmail_ValidEmail_ReturnsCorrectUser()
        {
            // Arrange
            string email = "john.doe@outlook.com";

            // Act
            UserEntity user = userManager.GetUserByEmail(email);

            // Assert
            Assert.IsNotNull(user);
            Assert.AreEqual(email, user.Email);
        }

        [TestMethod]
        public void TestGetUserByEmail_InvalidEmail_ReturnsNull()
        {
            // Arrange
            string email = "nonexistent.email@outlook.com";

            // Act
            UserEntity user = userManager.GetUserByEmail(email);

            // Assert
            Assert.IsNull(user);
        }

        [TestMethod]
        public void TestGetEmailByOrderId_ValidOrderId_ReturnsEmail()
        {
            // Arrange
            int orderId = 2; 

            // Act
            string email = userManager.GetEmailByOrderId(orderId);

            // Assert
            Assert.AreEqual("jane.smith@outlook.com", email);
        }
        [TestMethod]
        public void TestCreateCustomer_ValidDetails_CreatesCustomerSuccessfully()
        {
            // Arrange
            string firstName = "Alice";
            string lastName = "Brown";
            string phoneNumber = "065121234";
            string email = "alice.brown@outlook.com";
            string plainPassword = "securePassword123";
            string address = "456 Maple St";
            UserRole role = UserRole.Customer;

            // Act
            userManager.CreateCustomer(firstName, lastName, phoneNumber, email, plainPassword, address, role);
            UserEntity createdUser = userManager.GetUserByEmail(email);

            // Assert
            Assert.IsNotNull(createdUser);
            Assert.AreEqual(firstName, createdUser.FirstName);
            Assert.AreEqual(lastName, createdUser.LastName);
            Assert.AreEqual(phoneNumber, createdUser.PhoneNumber);
            Assert.AreEqual(email, createdUser.Email);
            Assert.AreEqual(address, createdUser.Address);
            Assert.AreEqual(role, createdUser.UserRole);
            Assert.IsTrue(createdUser.IsPassCorrect(plainPassword)); 
        }
        [TestMethod]
        public void TestDeleteUser_ValidUser_DeletesUserSuccessfully()
        {
            // Arrange
            int userIdToDelete = 1;
            UserEntity userBeforeDelete = userManager.GetUserById(userIdToDelete);

            // Assert
            Assert.IsNotNull(userBeforeDelete);

            // Act
            userManager.DeleteUser(userIdToDelete);

            // Assert
            UserEntity userAfterDelete = userManager.GetUserById(userIdToDelete);
            Assert.IsNull(userAfterDelete);
        }
    }
}
