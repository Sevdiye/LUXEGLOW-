using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    public class OrderItem
    {
        private Order order; 
        private int quantity;
        private Product product;

        public Order Order => order; 
        public int Quantity => quantity;
        public Product Product => product;

        
        public OrderItem(Order order, Product product, int quantity)
        {
            this.order = order;
            this.product = product;
            this.quantity = quantity;
        }
        public void UpdateQuantity(int newQuantity)
        {
            if (newQuantity > 0)
            {
                quantity = newQuantity;
            }
        }
    }

}
