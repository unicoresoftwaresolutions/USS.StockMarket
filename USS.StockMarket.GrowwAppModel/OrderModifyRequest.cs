using System;
using System.Collections.Generic;
using System.Text;

namespace USS.StockMarket.GrowwAppModel
{
    public class OrderModifyRequest
    {
        public string segment { get; set; }
        public string groww_order_id { get; set; }
    }
}
