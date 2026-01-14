using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Çiftlikproje.Animal
{
    public class ProductStock
    {
            public string Name { get; set; }
            public int Quantity { get; set; }
            public int Price { get; set; }

            public ProductStock()
            {
                Name = " ";
                Quantity = 0;
                Price = 0;
            }
        }
    }
