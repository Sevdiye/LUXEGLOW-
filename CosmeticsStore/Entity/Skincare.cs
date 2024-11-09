using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    public class Skincare: Product
    {
        private SkinType skinType;
        private string howToUse;

        public SkinType SkinType => skinType;
        public string HowToUse => howToUse;


        public Skincare(int id, string name, decimal price, string description, Category category, int quantity, string type, SkinType skinType, string howToUse, byte[] picture = null)
     : base(id, name, price, description, category, quantity, type, picture)
        {
            this.skinType = skinType;
            this.howToUse = howToUse;
        }
    }
}
