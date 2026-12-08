

using USS.Base.Model;

namespace USS.StockMarket.Model
{
    public partial class StockDetail : BaseEntityModel
    {

        public Guid? StockId { get; set; }
        public Guid? ExchangeId { get; set; }
        public int? exchange_token { get; set; }
        public string? groww_symbol { get; set; }
        public decimal LTP { get; set; }
        public decimal OP { get; set; }
        public decimal CP { get; set; }
        public decimal HP { get; set; }
        public decimal LP { get; set; }
        public string? series { get; set; }
        public string? underlying_symbol { get; set; }
        public int? underlying_exchange_token { get; set; }
        public DateOnly? expiry_date { get; set; }
        public double? strike_price { get; set; }
        public int? lot_size { get; set; }
        public string? tick_size { get; set; }
        public int? freeze_quantity { get; set; }
        public bool? is_reserved { get; set; }
        public byte? buy_allowed { get; set; }
        public byte? sell_allowed { get; set; }
        public string? internal_trading_symbol { get; set; }
        public byte? is_intraday { get; set; }
    
    
    
    }
}
