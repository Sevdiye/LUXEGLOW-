using DataAcceessLayer;
using Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTests
{
    public class FakeOrderDAO /*: IOrderDAO*/
    {
        private List<Order> _orders;
        private List<OrderItem> _orderItems;
        private List<Product> _products;
        private List<Category> _categories;
        private List<UserEntity> _users;

        public FakeOrderDAO()
        {
            _categories = new List<Category>
            {
                new Category(1, "Lipstick", "Makeup"),
                new Category(2, "Serum", "Skincare"),
            };

            _products = new List<Product>
            {
                new Makeup(1, "Red Lipstick", 10.99m, "Matte lipstick", _categories[0], 100, "Makeup", "Red", FinishType.Matte, Coverage.Full, null),
                new Makeup(2, "Nude Lipstick", 29.99m, "A moisturizing nude lipstick with a glossy finish", _categories[0], 50, "Makeup", "Beige", FinishType.Glossy, Coverage.Sheer, null),
                new Skincare(3, "Hydrate & Glow Moisturizer", 15.99m, "A deeply hydrating moisturizer for a radiant and refreshed look.", _categories[1], 30, "Skincare", SkinType.Dry, "Apply morning and night", null)
            };

        
            _orders = new List<Order>
            {
                new Order(1, new UserEntity(1, "John", "Doe", "123456789", "john.doe@outlook.com", "hashedPass", new byte[32], "123 Main St", UserRole.Customer), DateTime.Now, 100m, OrderStatus.Pending, "123 Main St", new List<OrderItem>
                {
                    new OrderItem(new Order(1,  new UserEntity(1, "John", "Doe", "123456789", "john.doe@outlook.com", "hashedPass", new byte[32], "123 Main St", UserRole.Customer), DateTime.Now, 100m, OrderStatus.Pending, "123 Main St", new List<OrderItem>()), _products[0], 3), 
                    new OrderItem(new Order(1,  new UserEntity(1, "John", "Doe", "123456789", "john.doe@outlook.com", "hashedPass", new byte[32], "123 Main St", UserRole.Customer), DateTime.Now, 100m, OrderStatus.Pending, "123 Main St", new List<OrderItem>()), _products[1], 5),
                    new OrderItem(new Order(2, new UserEntity(2, "Jane", "Smith", "987654321", "jane.smith@outlook.com", "hashedPass2", new byte[32], "456 Main St", UserRole.Customer), DateTime.Now, 100m, OrderStatus.Cart, "123 Main St", new List<OrderItem>()), _products[1], 5)
                })
            };
            _users = new List<UserEntity>
            {
               new UserEntity(1, "John", "Doe", "123456789", "john.doe@outlook.com", "hashedPass", new byte[32], "123 Main St", UserRole.Customer),
               new UserEntity(2, "Jane", "Smith", "987654321", "jane.smith@outlook.com", "hashedPass2", new byte[32], "456 Main St", UserRole.Customer)
            };
        }
        public void AddItemToCart(int userId, int productId, int quantity)
        {
            // Step 1: check if the user exists
            var user = _users.FirstOrDefault(u => u.Id == userId);
            if (user == null)
            {
                throw new Exception("User not found.");
            }

            // Step 2: check if a cart order exists for the user
            var cart = _orders.FirstOrDefault(o => o.User.Id == userId && o.Status == OrderStatus.Cart);
            if (cart == null)
            {
                // Step 3: create a new cart if one does not exist
                cart = new Order(
                    _orders.Count + 1,
                    user,
                    DateTime.Now,
                    0m,
                    OrderStatus.Cart,
                    null,
                    new List<OrderItem>()
                );
                _orders.Add(cart);
            }

            // Step 4: get the product
            var product = _products.FirstOrDefault(p => p.Id == productId);
            if (product == null)
            {
                throw new Exception("Product not found.");
            }

            // Step 5: check if the product is already in the cart
            var existingItem = cart.OrderItems.FirstOrDefault(oi => oi.Product.Id == productId);
            if (existingItem != null)
            {
                OrderItem updatedItem = new OrderItem(cart, product, existingItem.Quantity + quantity);

                cart.OrderItems.Remove(existingItem);
                cart.OrderItems.Add(updatedItem);
            }
            else
            {
                cart.OrderItems.Add(new OrderItem(cart, product, quantity));
            }

            // Step 6: update the total price of the cart
            decimal newTotalAmount = cart.OrderItems.Sum(oi => oi.Product.Price * oi.Quantity);

            Order updatedOrder = new Order(
                cart.Id,
                cart.User,
                cart.OrderDate,
                newTotalAmount,
                cart.Status,
                cart.Address,
                cart.OrderItems
            );

            _orders.Remove(cart);
            _orders.Add(updatedOrder);
        }


        public Order GetCartByUserId(int userId)
        {
            return _orders.FirstOrDefault(o => o.User.Id == userId && o.Status == OrderStatus.Cart);
        }

    }
}
