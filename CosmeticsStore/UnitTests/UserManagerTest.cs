using Microsoft.VisualStudio.TestTools.UnitTesting;
using UnitTest;
using Entity;
using Manager;
using System.Collections.Generic;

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
        public void AddUser_ShouldAddUser()
        {
            // Arrange
            var user = new UserEntity(
                1,
                "John",
                "Doe",
                "1234567890",
                "john.doe@example.com",
                "hashedPassword",
                new byte[] { 1, 2, 3 },
                "123 Main St",
                UserRole.Customer
            );

            // Act
            userManager.AddUser(user);

            // Assert
            var users = fakeUserDAO.GetAllUsers();
            Assert.AreEqual(1, users.Count);
            Assert.AreEqual("john.doe@example.com", users[0].Email);
        }

        [TestMethod]
        public void UpdateUser_ShouldUpdateUser()
        {
            // Arrange
            var user = new UserEntity(
                1,
                "John",
                "Doe",
                "1234567890",
                "john.doe@example.com",
                "hashedPassword",
                new byte[] { 1, 2, 3 },
                "123 Main St",
                UserRole.Customer
            );
            fakeUserDAO.AddUser(user);

            var updatedUser = new UserEntity(
                1,
                "John",
                "Doe",
                "0987654321",
                "john.doe@example.com",
                "newHashedPassword",
                new byte[] { 4, 5, 6 },
                "456 Another St",
                UserRole.Admin
            );

            // Act
            userManager.UpdateUser(updatedUser);

            // Assert
            var users = fakeUserDAO.GetAllUsers();
            Assert.AreEqual(1, users.Count);
            Assert.AreEqual("0987654321", users[0].PhoneNumber);
            Assert.AreEqual("456 Another St", users[0].Address);
            Assert.AreEqual(UserRole.Admin, users[0].UserRole);
        }

        [TestMethod]
        public void GetAllUsers_ShouldReturnAllUsers()
        {
            // Arrange
            var user1 = new UserEntity(
                1,
                "John",
                "Doe",
                "1234567890",
                "john.doe@example.com",
                "hashedPassword",
                new byte[] { 1, 2, 3 },
                "123 Main St",
                UserRole.Customer
            );
            var user2 = new UserEntity(
                2,
                "Jane",
                "Smith",
                "0987654321",
                "jane.smith@example.com",
                "hashedPassword",
                new byte[] { 1, 2, 3 },
                "456 Elm St",
                UserRole.Customer
            );
            fakeUserDAO.AddUser(user1);
            fakeUserDAO.AddUser(user2);

            // Act
            var users = userManager.GetAllUsers();

            // Assert
            Assert.AreEqual(2, users.Count);
        }

        [TestMethod]
        public void GetUserByEmail_ShouldReturnCorrectUser()
        {
            // Arrange
            var user = new UserEntity(
                1,
                "John",
                "Doe",
                "1234567890",
                "john.doe@example.com",
                "hashedPassword",
                new byte[] { 1, 2, 3 },
                "123 Main St",
                UserRole.Customer
            );
            fakeUserDAO.AddUser(user);

            // Act
            var result = userManager.GetUserByEmail("john.doe@example.com");

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual("john.doe@example.com", result.Email);
        }
    }
}
