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


        public Skincare(int id, string name, decimal price, string description, SkinType skinType, string howToUse)
            : base(id, name, price, description)
        {
            this.skinType = skinType;
            this.howToUse = howToUse;
        }
    }
}
