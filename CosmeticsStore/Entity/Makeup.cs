using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    public class Makeup: Product
    {
        private FinishType finishType;
        private Coverage coverage;
        private string color;

        public FinishType FinishType => finishType;
        public Coverage Coverage => coverage;
        public string Color => color;

        public Makeup(int id, string name, decimal price, string description, Category category, int quantity, string type, string color, FinishType finishType, Coverage coverage, string picture = null)
      : base(id, name, price, description, category, quantity, type, picture)
        {
            this.color = color;
            this.finishType = finishType;
            this.coverage = coverage;
        }
    }
}
