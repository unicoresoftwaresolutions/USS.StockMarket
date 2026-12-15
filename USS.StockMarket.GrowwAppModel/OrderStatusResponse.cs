using System;
using System.Collections.Generic;
using System.Text;

namespace USS.StockMarket.GrowwAppModel
{
    public class OrderStatusResponse
    {
        public string groww_order_id { get; set; }
        public string order_status { get; set; }
        public int filled_quantity { get; set; }
        public string order_reference_id { get; set; }
    }
}
