using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Generics2.Entities
{
    class Products
    {
        public string name { get; private set; }
        public double value { get; private set; }

        public Products(string name, double value) //constructor implementation
        {
            this.name = name;
            this.value = value;
        }
    }
}
