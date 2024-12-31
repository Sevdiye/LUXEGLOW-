using Microsoft.VisualStudio.TestTools.UnitTesting;
using UnitTest;
using Entity;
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
          //  userManager = new UserManager(fakeUserDAO);

          
        }

    }
}
