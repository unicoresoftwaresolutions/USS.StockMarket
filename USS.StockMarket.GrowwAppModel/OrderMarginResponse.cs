using System;
using System.Collections.Generic;
using System.Text;

namespace USS.StockMarket.GrowwAppModel
{
    public class OrderMarginResponse
    {

        public float exposure_required { get; set; }
        public float span_required { get; set; }
        public float option_buy_premium { get; set; }
        public float brokerage_and_charges { get; set; }
        public float total_requirement { get; set; }
        public float cash_cnc_margin_required { get; set; }
        public float cash_mis_margin_required { get; set; }
        public float physical_delivery_margin_requirement { get; set; }


    }
}
