//using Microsoft.VisualStudio.TestTools.UnitTesting;
//using Moq;
//using Manager;
//using Entity;
//using DataAcceessLayer;
//using System.Collections.Generic;

//namespace UnitTests
//{
//    [TestClass]
//    public class UserManagerTests
//    {
//        private Mock<IUserDAO> mockUserDAO;
//        private UserManager userManager;

//        [TestInitialize]
//        public void Setup()
//        {
//            mockUserDAO = new Mock<IUserDAO>();
//            userManager = new UserManager(mockUserDAO.Object);
//        }

//        [TestMethod]
//        public void AddUser_ShouldCallAddUserOnDAO()
//        {
//            // Arrange
//            var user = new UserEntity(1, "Lara", "Smith", "0612345678", "larasmith@outlook.com", "Test@12345", new byte[16], "123 Street", UserRole.Customer);

//            // Act
//            userManager.AddUser(user);

//            // Assert
//            mockUserDAO.Verify(dao => dao.AddUser(It.Is<UserEntity>(u => u == user)), Times.Once);
//        }

//        [TestMethod]
//        public void CreateCustomer_ShouldGenerateUserAndCallAddUserOnDAO()
//        {
//            // Arrange
//            string firstName = "John";
//            string lastName = "Smith";
//            string phoneNumber = "0612345678";
//            string email = "larasmith@outlook.com";
//            string plainPassword = "Test@12345";
//            string address = "123 Street";
//            UserRole userRole = UserRole.Customer;

//            // Act
//            userManager.CreateCustomer(firstName, lastName, phoneNumber, email, plainPassword, address, userRole);

//            // Assert
//            mockUserDAO.Verify(dao => dao.AddUser(It.Is<UserEntity>(u =>
//                u.FirstName == firstName &&
//                u.LastName == lastName &&
//                u.PhoneNumber == phoneNumber &&
//                u.Email == email &&
//                u.Address == address &&
//                u.UserRole == userRole &&
//                u.Password != plainPassword 
//            )), Times.Once);
//        }

//        [TestMethod]
//        public void UpdateUser_ShouldCallUpdateUserOnDAO()
//        {
//            // Arrange
//            var user = new UserEntity(1, "Lara", "Smith", "0612345678", "larasmith@outlook.com", "Test@12345", new byte[16], "456 Avenue", UserRole.Admin);

//            // Act
//            userManager.UpdateUser(user);

//            // Assert
//            mockUserDAO.Verify(dao => dao.UpdateUser(It.Is<UserEntity>(u => u == user)), Times.Once);
//        }

//        [TestMethod]
//        public void FindUser_ShouldReturnUserIfCredentialsAreCorrect()
//        {
//            // Arrange
//            string email = "larasmith@outlook.com";
//            string password = "Test@12345";
//            var user = new UserEntity(1, "Lara", "Smith", "0612345678", email, "Test@12345", new byte[16], "123 Street", UserRole.Customer);
//            mockUserDAO.Setup(dao => dao.GetUserByEmail(email)).Returns(user);
//            user.IsPassCorrect(password); 

//            // Act
//            var result = userManager.FindUser(email, password);

//            // Assert
//            Assert.IsNotNull(result);
//            Assert.AreEqual(user, result);
//        }

//        [TestMethod]
//        public void FindUser_ShouldReturnNullIfCredentialsAreIncorrect()
//        {
//            // Arrange
//            string email = "larasmith@outlook.com";
//            string password = "wrongPassword";
//            var user = new UserEntity(1, "Lara", "Smith", "0612345678", email, "Test@12345", new byte[16], "123 Street", UserRole.Customer);
//            mockUserDAO.Setup(dao => dao.GetUserByEmail(email)).Returns(user);
//            user.IsPassCorrect(password); 

//            // Act
//            var result = userManager.FindUser(email, password);

//            // Assert
//            Assert.IsNull(result);
//        }

//        [TestMethod]
//        public void IsEmailInUse_ShouldReturnTrueIfEmailExists()
//        {
//            // Arrange
//            string email = "larasmith@outlook.com";
//            mockUserDAO.Setup(dao => dao.GetUserByEmail(email)).Returns(new UserEntity());

//            // Act
//           // bool result = userManager.IsEmailInUse(email);

//            // Assert
//          //  Assert.IsTrue(result);
//        }

//        [TestMethod]
//        public void IsEmailInUse_ShouldReturnFalseIfEmailDoesNotExist()
//        {
//            // Arrange
//            string email = "jake@gmail.com";
//            mockUserDAO.Setup(dao => dao.GetUserByEmail(email)).Returns((UserEntity)null);

//            // Act
//        //    bool result = userManager.IsEmailInUse(email);

//            // Assert
//           // Assert.IsFalse(result);
//        }
//    }
//}
