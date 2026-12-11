using System;
using System.Collections.Generic;
using System.Text;

namespace USS.StockMarket.GrowwAppModel
{
    public class OrderCancelResponse
    {
        public string groww_order_id { get; set; }
        public string order_status { get; set; }
    }
}
