using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    public class Review
    {
        private int id;
        private UserEntity user;
        private Order order;
        private Product product;
        private string description;
        private int stars;

        public int Id => id;
        public UserEntity User => user;
        public Order Order => order;
        public Product Product => product;
        public string Description => description;
        public int Stars => stars;

        public Review() { }
        public Review(int id, UserEntity user, Order order, Product product, string description, int stars)
        {
            this.id = id;
            this.user = user;
            this.order = order;
            this.product = product;
            this.description = description;
            this.stars = stars;
        }
    }
}

