using System;
using System.Collections.Generic;
using System.Text;

namespace USS.StockMarket.GrowwAppModel
{
    public class CommodityMargin
    {
        public float commodity_span_margin { get; set; }
        public float commodity_exposure_margin { get; set; }
        public float commodity_tender_margin { get; set; }
        public float commodity_special_margin { get; set; }
        public float commodity_additional_margin { get; set; }
        public float commodity_unrealised_m2m { get; set; }
        public float commodity_realised_m2m { get; set; }
    }
}
