using DataAcceessLayer;
using Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTests
{
    public class FakeOrderDAO : IOrderDAO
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
            UserEntity user = _users.FirstOrDefault(u => u.Id == userId);
            if (user == null)
            {
                throw new Exception("User not found.");
            }

            //step 2: check if a cart order exists for the user
            Order cart = _orders.FirstOrDefault(o => o.User.Id == userId && o.Status == OrderStatus.Cart);
            if (cart == null)
            {
                //step 3: create a new cart if one does not exist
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

            //step 4: get the product
            Product product = _products.FirstOrDefault(p => p.Id == productId);
            if (product == null)
            {
                throw new Exception("Product not found.");
            }

            //step 5: check if the product is already in the cart
            OrderItem existingItem = cart.OrderItems.FirstOrDefault(oi => oi.Product.Id == productId);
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
        public List<Order> GetOrdersByUserId(int userId)
        {
            return _orders
                .Where(o => o.User.Id == userId && o.Status != OrderStatus.Cart)
                .ToList();
        }
        public List<OrderItem> GetOrderItemsByOrderId(int orderId)
        {
            Order order = _orders.FirstOrDefault(o => o.Id == orderId);
            return order?.OrderItems ?? new List<OrderItem>();  //empty list if order is not found
        }
        public Dictionary<string, int> GetProductCategoryPurchaseCount()
        {
            Dictionary<string,int> categoryCount = new Dictionary<string, int>();

            foreach (var order in _orders)
            {
                foreach (var orderItem in order.OrderItems)
                {
                    string category = orderItem.Product.Category.Name;

                    if (categoryCount.ContainsKey(category))
                    {
                        categoryCount[category] += orderItem.Quantity;
                    }
                    else
                    {
                        categoryCount[category] = orderItem.Quantity;
                    }
                }
            }

            return categoryCount;
        }
        public List<Order> GetAllOrders()
        {
            List<Order> orders = new List<Order>();

            foreach (var order in _orders)
            {
                List<OrderItem> orderItems = GetOrderItemsByOrderId(order.Id);
                orders.Add(new Order(
                    order.Id,
                    order.User,
                    order.OrderDate,
                    order.TotalAmount,
                    order.Status,
                    order.Address,
                    orderItems
                ));
            }

            return orders;
        }
        public Order GetOrderById(int orderId)
        {
            Order order = _orders.FirstOrDefault(o => o.Id == orderId);

            if (order != null)
            {
  
                List<OrderItem> items = GetOrderItemsByOrderId(orderId);

                return new Order(
                    order.Id,
                    order.User,
                    order.OrderDate,
                    order.TotalAmount,
                    order.Status,
                    order.Address,
                    items
                );
            }

            return null;
        }
        public void CancelOrder(int orderId)
        {
            Order order = _orders.FirstOrDefault(o => o.Id == orderId);

            if (order != null)
            {
                Order updatedOrder = new Order(
                    order.Id,
                    order.User,
                    order.OrderDate,
                    order.TotalAmount,
                    OrderStatus.Cancelled, 
                    order.Address,
                    order.OrderItems
                );

                
                _orders.Remove(order);
                _orders.Add(updatedOrder);
            }
            else
            {
                throw new Exception("Order not found.");
            }
        }

        public void RemoveOrderItem(int orderId, int productId)
        {
            Order order = _orders.FirstOrDefault(o => o.Id == orderId);

            if (order != null)
            {
                OrderItem orderItem = order.OrderItems.FirstOrDefault(oi => oi.Product.Id == productId);
                if (orderItem != null)
                {
                    order.OrderItems.Remove(orderItem);
                    UpdateOrderTotalAmount(orderId);
                }
                else
                {
                    throw new Exception("Order item not found.");
                }
            }
            else
            {
                throw new Exception("Order not found.");
            }
        }

        public void UpdateOrderTotalAmount(int orderId)
        {
            Order order = _orders.FirstOrDefault(o => o.Id == orderId);
            if (order != null)
            {
                decimal totalAmount = order.OrderItems.Sum(oi => oi.Quantity * oi.Product.Price);

                Order updatedOrder = new Order(
                    order.Id,
                    order.User,
                    order.OrderDate,
                    totalAmount,
                    order.Status,
                    order.Address,
                    order.OrderItems
                );

                _orders.Remove(order);
                _orders.Add(updatedOrder);
            }
            else
            {
                throw new Exception("Order not found.");
            }
        }


        public void UpdateOrderAddress(int orderId, string newAddress)
        {
            Order order = _orders.FirstOrDefault(o => o.Id == orderId);
            if (order != null)
            {
                Order updatedOrder = new Order(
                    order.Id,
                    order.User,
                    order.OrderDate,
                    order.TotalAmount,
                    order.Status,
                    newAddress,
                    order.OrderItems
                );
                _orders.Remove(order);
                _orders.Add(updatedOrder);
            }
            else
            {
                throw new Exception("Order not found.");
            }
        }
        public void UpdateOrderStatus(int orderId, OrderStatus newStatus)
        {
            Order order = _orders.FirstOrDefault(o => o.Id == orderId);
            if (order != null)
            {
                Order updatedOrder = new Order(
                    order.Id,
                    order.User,
                    order.OrderDate,
                    order.TotalAmount,
                    newStatus,
                    order.Address,
                    order.OrderItems
                );
                _orders.Remove(order);
                _orders.Add(updatedOrder);
            }
            else
            {
                throw new Exception("Order not found.");
            }
        }
        public void UpdateProductQuantity(int productId, int newQuantity)
        {
            OrderItem orderItem = _orderItems.FirstOrDefault(oi => oi.Product.Id == productId);
            if (orderItem != null && orderItem.Product.Quantity >= newQuantity)
            {
                Product updatedProduct = new Product(
                    orderItem.Product.Id,
                    orderItem.Product.Name,
                    orderItem.Product.Price,
                    orderItem.Product.Description,
                    orderItem.Product.Category, 
                    orderItem.Product.Quantity - newQuantity, 
                    orderItem.Product.Type,
                    orderItem.Product.Image
                );


                OrderItem updatedOrderItem = new OrderItem(
                    orderItem.Order,
                    updatedProduct,
                    orderItem.Quantity
                );

         
                Order order = _orders.FirstOrDefault(o => o.Id == orderItem.Order.Id);
                if (order != null)
                {
                    List<OrderItem> updatedOrderItems = order.OrderItems.Select(oi => oi.Product.Id == productId ? updatedOrderItem : oi).ToList();
                    Order updatedOrder = new Order(
                        order.Id,
                        order.User,
                        order.OrderDate,
                        order.TotalAmount,
                        order.Status,
                        order.Address,
                        updatedOrderItems
                    );
                    _orders.Remove(order);
                    _orders.Add(updatedOrder);
                }
            }
            else
            {
                throw new Exception($"Product {productId} not found or insufficient stock.");
            }
        }

        public int GetOrderCountByUserId(int userId)
        {
            return _orders.Count(o => o.User.Id == userId && o.Status != OrderStatus.Cart && o.Status != OrderStatus.Cancelled);
        }
        public void SetOrderDate(int orderId, DateTime orderDate)
        {
            Order order = _orders.FirstOrDefault(o => o.Id == orderId);

            if (order != null)
            {
                Order updatedOrder = new Order(
                    order.Id,
                    order.User,
                    orderDate,
                    order.TotalAmount,
                    order.Status,
                    order.Address,
                    order.OrderItems
                );

                _orders.Remove(order);
                _orders.Add(updatedOrder);
            }
            else
            {
                throw new Exception("Order not found.");
            }
        }
        public void UpdateOrderItemQuantity(int orderId, int productId, int newQuantity)
        {
            Order order = _orders.FirstOrDefault(o => o.Id == orderId);
            if (order == null)
            {
                throw new Exception("Order not found.");
            }
            var orderItem = order.OrderItems.FirstOrDefault(oi => oi.Product.Id == productId);
            if (orderItem == null)
            {
                throw new Exception("Order item not found.");
            }

            if (newQuantity <= 0)
            {
                order.OrderItems.Remove(orderItem);
            }
            else
            {
                OrderItem updatedOrderItem = new OrderItem(order, orderItem.Product, newQuantity);
                order.OrderItems.Remove(orderItem);
                order.OrderItems.Add(updatedOrderItem);
            }
            UpdateOrderTotalAmount(orderId);
        }
    }
}
