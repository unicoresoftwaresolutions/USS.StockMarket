using System;
using System.Collections.Generic;
using System.Text;

namespace USS.StockMarket.GrowwAppModel
{
    public class Quote
    {
        //{"oi_day_change_percentage":0.0,"open_interest":null,"previous_open_interest":null,"total_buy_quantity":569355,"total_sell_quantity":878642,"volume":40660855,"week_52_high":289.0,"week_52_low":125.0}

        public float? average_price { get; set; }
        public float? bid_quantity { get; set; }
        public float? bid_price { get; set; }
        public float? day_change { get; set; }
        public float? day_change_perc { get; set; }
        public float? upper_circuit_limit { get; set; }
        public float? lower_circuit_limit { get; set; }
        public OHLC ohlc { get; set; }
        public Depth depth { get; set; }

        public float? last_price { get; set; }
        public float? low_trade_range { get; set; }
        public float? high_trade_range { get; set; }
        public float? implied_volatility { get; set; }
        public int? last_trade_quantity { get; set; }
        public long? last_trade_time { get; set; }
        public float? market_cap { get; set; }
        public float? offer_price { get; set; }
        public int? offer_quantity { get; set; }
        public float? oi_day_change { get; set; }
        public float? oi_day_change_percentage { get; set; }
        public float? open_interest { get; set; }
        public float? previous_open_interest { get; set; }
        public int? total_buy_quantity { get; set; }
        public int? total_sell_quantity { get; set; }
        public int? volume { get; set; }
        public float? week_52_high { get; set; }
        public float? week_52_low { get; set; }


    }
}
