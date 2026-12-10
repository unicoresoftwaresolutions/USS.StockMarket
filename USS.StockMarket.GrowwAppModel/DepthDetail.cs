using System;
using System.Collections.Generic;
using System.Text;

namespace USS.StockMarket.GrowwAppModel
{
    public class DepthDetail
    {
        public float? price { get; set; }
        public int? quantity { get; set; }
        public int? orderCount { get; set; }
    }
}
