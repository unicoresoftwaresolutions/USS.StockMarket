namespace USS.StockMarket.GrowwAppModel
{
    public class UserDetail
    {
        public Guid vendor_user_id { get; set; }
        public string ucc { get; set; }
        public bool nse_enabled { get; set; }
        public bool bse_enabled { get; set; }
        public bool ddpi_enabled { get; set; }
        public List<string> active_segments { get; set; }
    }
}
