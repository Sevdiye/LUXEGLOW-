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
                    new OrderItem(new Order(1, new UserEntity(1, "John", "Doe", "123456789", "john.doe@outlook.com", "hashedPass", new byte[32], "123 Main St", UserRole.Customer), DateTime.Now, 100m, OrderStatus.Pending, "123 Main St", new List<OrderItem>()), _products[0], 3), 
                    new OrderItem(new Order(1, new UserEntity(1, "John", "Doe", "123456789", "john.doe@example.com", "hashedPass", new byte[32], "123 Main St", UserRole.Customer), DateTime.Now, 100m, OrderStatus.Pending, "123 Main St", new List<OrderItem>()), _products[1], 5),
                })
            };
        }



    }
}
