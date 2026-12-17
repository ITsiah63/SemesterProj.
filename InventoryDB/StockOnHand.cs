using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryDB
{
    public class StockOnHand
    {
        public int ProductID { get; set; }
        public int LocationID { get; set; }
        public int Quantity { get; set; }

        public StockOnHand()
        {
        }

        public StockOnHand(int productID,
                           int locationID,
                           int quantity)
        {
            ProductID = productID;
            LocationID = locationID;
            Quantity = quantity;
        }
    }
}
