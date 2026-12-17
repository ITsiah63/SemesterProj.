using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryDB
{
    public class Location
    {
        public int LocationID { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string Type { get; set; }

        public Location()
        {
        }

        public Location(string name,
                        string address,
                        string type)
        {
            Name = name;
            Address = address;
            Type = type;
        }
    }
}
