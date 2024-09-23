using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    internal class Item
    {
        private int id; 
        private int quantity;
        private Product product;

        public int Id => id; 
        public int Quantity => quantity;
        public Product Product => product;

        
        public Item(int id, Product product, int quantity)
        {
            this.id = id;
            this.product = product;
            this.quantity = quantity;
        }
    }
}
