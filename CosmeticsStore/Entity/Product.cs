using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    public class Product
    {
        private int id;
        private string name;
        private decimal price;
        private string description;
        private Category category;
        private int quantity;
        private string type;
        private byte[] image;

        public int Id => id;
        public string Name => name;
        public decimal Price => price;
        public string Description => description;
        public Category Category => category;
        public int Quantity => quantity;
        public string Type => type;
        public byte[] Image => image;
        private Dictionary<string, object> extraData = new Dictionary<string, object>();
        public Product(int id, string name, decimal price, string description, Category category, int quantity, string type, byte[] image)
        {
            this.id = id;
            this.name = name;
            this.price = price;
            this.description = description;
            this.category = category;
            this.quantity = quantity; 
            this.type = type;
            this.image = image;
        }
        public void SetExtraData(string key, object value)
        {
            extraData[key] = value;
        }

        // Method to retrieve extra data
        public object GetExtraData(string key)
        {
            return extraData.ContainsKey(key) ? extraData[key] : null;
        }
    }
}
