using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    public class Category
    {
        private int id;
        private string name;
        private string type;

        public int Id => id;
        public string Name => name;
        public string Type => type;

        public Category(int id, string name, string type)
        {
            this.id = id;
            this.name = name;     
            this.type = type;
        }
    }
}
