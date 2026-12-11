using System;
using System.Collections.Generic;
using System.Text;

namespace USS.StockMarket.GrowwAppModel
{
    public class OrderDetail
    {
        public string groww_order_id { get; set; }
        public string trading_symbol { get; set; }
        public string order_status { get; set; }
        public string remark { get; set; }
        public int quantity { get; set; }
        public decimal price { get; set; }
        public decimal trigger_price { get; set; }
        public int filled_quantity { get; set; }
        public int remaining_quantity { get; set; }
        public decimal average_fill_price { get; set; }
        public int deliverable_quantity { get; set; }
        public string amo_status { get; set; }
        public string validity { get; set; }
        public string exchange { get; set; }
        public string order_type { get; set; }
        public string transaction_type { get; set; }
        public string segment { get; set; }
        public string product { get; set; }
        public DateTime created_at { get; set; }
        public DateTime exchange_time { get; set; }
        public DateTime trade_date { get; set; }
        public string order_reference_id { get; set; }
    }
}
