using System;
using System.Collections.Generic;
using System.Text;

namespace USS.StockMarket.GrowwAppModel
{
    public class EquityMargin
    {        

        public float net_equity_margin_used { get; set; }
        public float cnc_margin_used { get; set; }
        public float mis_margin_used { get; set; }
        public float cnc_balance_available { get; set; }
        public float mis_balance_available { get; set; }

    }
}
