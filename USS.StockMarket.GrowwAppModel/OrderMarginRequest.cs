using System;
using System.Collections.Generic;
using System.Text;

namespace USS.StockMarket.GrowwAppModel
{
    public class OrderMarginRequest
    {
        public string trading_symbol { get; set; }
        public string transaction_type { get; set; } //BUY / SELL
        public int quantity { get; set; }
        public float price { get; set; }
        public string order_type { get; set; } //LIMIT / MARKET
        public string product { get; set; } //MIS / CNC
        public string exchange { get; set; }     // NSE / BSE
    }
}
