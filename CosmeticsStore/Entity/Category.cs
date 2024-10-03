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
        

        public int Id => id;
        public string Name => name;


        public Category(int id, string name)
        {
            this.id = id;
            this.name = name;
          
        }
    }
}
