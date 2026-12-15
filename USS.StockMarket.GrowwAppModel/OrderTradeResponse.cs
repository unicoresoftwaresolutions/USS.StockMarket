using System;
using System.Collections.Generic;
using System.Text;

namespace USS.StockMarket.GrowwAppModel
{
    public class OrderTradeResponse
    {

        public float price { get; set; }
        public string isin { get; set; }
        public int quantity { get; set; }
        public string groww_order_id { get; set; }
        public string groww_trade_id { get; set; }
        public string exchange_trade_id { get; set; }
        public string exchange_order_id { get; set; }
        public string trade_status { get; set; }
        public string trading_symbol { get; set; }
        public string remark { get; set; }
        public string exchange { get; set; }
        public string segment { get; set; }
        public string product { get; set; }
        public string transaction_type { get; set; }
        public DateTime created_at { get; set; }
        public DateTime settlement_number { get; set; }
        public string MyProperty { get; set; }



    }
}
