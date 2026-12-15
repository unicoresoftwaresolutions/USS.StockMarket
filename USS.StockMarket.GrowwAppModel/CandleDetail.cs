using System;
using System.Collections.Generic;
using System.Text;

namespace USS.StockMarket.GrowwAppModel
{
    public class CandleDetail
    {
        public string candle_time { get; set; }
        public float OpenPrice { get; set; }
        public float HighPrice { get; set; }
        public float LowPrice { get; set; }
        public float ClosePrice { get; set; }
        public int Volume { get; set; }
        public float? OpenInterest { get; set; }
    }
}
