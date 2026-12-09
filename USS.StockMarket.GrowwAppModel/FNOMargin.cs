using System;
using System.Collections.Generic;
using System.Text;

namespace USS.StockMarket.GrowwAppModel
{
    public class FNOMargin
    {
        public float net_fno_margin_used { get; set; }
        public float span_margin_used { get; set; }
        public float exposure_margin_used { get; set; }
        public float future_balance_available { get; set; }
        public float option_buy_balance_available { get; set; }
        public float option_sell_balance_available { get; set; }

    }
}
