using System;
using System.Collections.Generic;
using System.Text;

namespace USS.StockMarket.GrowwAppModel
{
    public class CandleResponse
    {
        public List<List<object>> candles { get; set; }
        public float closing_price { get; set; }
        public string start_time { get; set; }
        public string end_time { get; set; }
        public int interval_in_minutes { get; set; }
    }
}
