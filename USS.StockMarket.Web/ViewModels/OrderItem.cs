using USS.StockMarket.GrowwAppModel;

namespace USS.StockMarket.Web.ViewModels
{
    public class OrderItem
    {
        public string Symbol { get; set; }
        public int BuyQty { get; set; }
        public int SellQty { get; set; }
        public decimal BuyPrice { get; set; }
        public decimal BuyAvgPrice { get; set; }
        public decimal SellPrice { get; set; }
        public decimal SellAvgPrice { get; set; }
        public IEnumerable<OrderDetail> data { get; set; }
        public string OrderStatus { get; set; }
        public bool IsShown { get; set; }
    }
}
