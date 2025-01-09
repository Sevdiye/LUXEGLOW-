using Entity;
using Manager;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnitTest;

namespace UnitTests
{
    [TestClass]
    public class AlgorithmManagerTest
    {
        private FakeProductDAO fakeProductDAO;
        private FakeOrderDAO fakeOrderDAO;
        // private List<Order> _orders = new List<Order>();
        //private List<Product> _products = new List<Product>();
        private AlgorithmManager algorithmManager;
        [TestInitialize]
        public void Setup()
        {
            fakeProductDAO = new FakeProductDAO();
            fakeOrderDAO = new FakeOrderDAO();
            algorithmManager = new AlgorithmManager(fakeOrderDAO, fakeProductDAO);
        }
        //[TestClass]
    }
}
