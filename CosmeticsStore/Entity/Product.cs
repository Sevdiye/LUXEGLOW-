using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    public abstract class Product
    {
        private int id;
        private string name;
        private decimal price;
        private string description;

        public int Id => id;
        public string Name => name;
        public decimal Price => price;
        public string Description => description;

        public Product(int id, string name, decimal price, string description)
        {
            this.id = id;
            this.name = name;
            this.price = price;
            this.description = description;
        }    
        public decimal CalculateShippingCost()
        {
       
            if (Price > 50)
            {
                return 0m; 
            }
            else
            {
                
                return 5m;
            }
        }
    }
}
