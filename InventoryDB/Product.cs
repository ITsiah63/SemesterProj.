using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryDB
{
    public class Product
    {
        public int ProductID { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public decimal UnitPrice { get; set; }

        public Product()
        {
        }

        public Product(string name,
                       string description,
                       string category,
                       decimal unitPrice)
        {
            Name = name;
            Description = description;
            Category = category;
            UnitPrice = unitPrice;
        }
    }
}
