using System;
using System.Collections.Generic;
using System.Text;

namespace USS.StockMarket.GrowwAppModel
{
    public class UserMargin
    {
        
        public float clear_cash { get; set; }
        public float net_margin_used { get; set; }
        public float brokerage_and_charges { get; set; }
        public float collateral_used { get; set; }
        public float collateral_available { get; set; }
        public float adhoc_margin { get; set; }
        public FNOMargin fno_margin_details { get; set; }
        public EquityMargin equity_margin_details { get; set; }
        public CommodityMargin commodity_margin_details { get; set; }

    }
}
