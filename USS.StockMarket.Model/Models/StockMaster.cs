

using USS.Base.Model;

namespace USS.StockMarket.Model
{
    public partial class StockMaster : BaseEntityModel
    {

        public string? trading_symbol { get; set; }
        public string? name { get; set; }
        public string? instrument_type { get; set; }
        public string? segment { get; set; }
        public string? isin { get; set; }
    
    
    
    }
}
