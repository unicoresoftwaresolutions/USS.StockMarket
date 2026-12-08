using System;
using System.Collections.Generic;
using System.Text;

namespace USS.StockMarket.GrowwApp
{
    public class GrowwResponse<T>
    {
        public string status { get; set; }
        public T payload { get; set; }
    }
}
