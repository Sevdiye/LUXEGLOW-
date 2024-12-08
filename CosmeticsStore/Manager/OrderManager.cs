using System.Collections.Generic;
using DataAcceessLayer;
using Entity;

namespace Manager
{
    public class OrderManager
    {
        private readonly IOrderDAO orderDAO;
        private readonly IUserDAO userDAO;
        public OrderManager(IOrderDAO orderDAO, IUserDAO userDAO)
        {
            this.orderDAO = orderDAO;
            this.userDAO = userDAO;
        }

        public void AddOrder(Order order)
        {
            this.orderDAO.AddOrder(order);
        }

        public List<Order> GetOrdersByUserId(int userId)
        {
            return this.orderDAO.GetOrdersByUserId(userId);
        }

        public void AddOrderItem(OrderItem orderItem)
        {
            this.orderDAO.AddOrderItem(orderItem);
        }
        public Order GetUserCart(int userId)
        {
            return this.orderDAO.GetCartByUserId(userId);
        }
        public bool AddProductToOrder(int userId, Product product, int quantity)
        {
            UserEntity user = this.userDAO.GetUserById(userId);
            if (user == null)
            {
                throw new Exception("User not found.");
            }

            Order cart = GetUserCart(userId);
            if (cart == null)
            {
                cart = new Order(0, user, DateTime.Now, 0m, OrderStatus.Cart); 
                this.orderDAO.AddOrder(cart);
            }

            //var orderItem = new OrderItem(order.Id, product, quantity);
            //this.orderDAO.AddOrderItem(orderItem);

           
            //cart.TotalAmount += product.Price * quantity;
            //this.orderDAO.UpdateOrderTotal(cart.Id, cart.TotalAmount);

            return true;
        }

    }
}
