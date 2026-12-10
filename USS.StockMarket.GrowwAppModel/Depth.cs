using System;
using System.Collections.Generic;
using System.Text;

namespace USS.StockMarket.GrowwAppModel
{
    public class Depth
    {
        public List<DepthDetail> buy { get; set; }
        public List<DepthDetail> sell { get; set; }
    }
}
