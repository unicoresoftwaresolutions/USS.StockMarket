namespace USS.StockMarket.Web
{
    public class SMConfig
    {
        public float AvailableAmount { get; set; } = 10000;
        public float LimitPer { get; set; } = 50;
        public double LimitAmt { get => Math.Round(AvailableAmount * LimitPer / 100, 2); set; }
        public int MinQty { get; set; } = 10;
        public double MaxStockPrice { get => Math.Round(LimitAmt / MinQty, 2); set; }
    }
}
