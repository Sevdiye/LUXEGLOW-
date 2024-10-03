using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    public class OrderItem
    {
        private int id; 
        private int quantity;
        private Product product;

        public int Id => id; 
        public int Quantity => quantity;
        public Product Product => product;

        
        public OrderItem(Product product, int quantity)
        {
            this.product = product;
            this.quantity = quantity;
        }
    }
}
