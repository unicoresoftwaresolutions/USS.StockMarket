using System;
using System.Collections.Generic;
using System.Text;

namespace USS.StockMarket.GrowwAppModel
{
    public class OrderCreateRequest
    {
        public string trading_symbol { get; set; }
        public int quantity { get; set; }
        public decimal price { get; set; }
        public decimal trigger_price { get; set; }
        public string validity { get; set; }
        public string exchange { get; set; }
        public string segment { get; set; }
        public string product { get; set; }
        public string order_type { get; set; }
        public string transaction_type { get; set; }
        public string order_reference_id { get; set; }
    }
}
