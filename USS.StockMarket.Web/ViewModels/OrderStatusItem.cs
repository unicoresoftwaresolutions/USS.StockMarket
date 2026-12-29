using USS.StockMarket.GrowwAppModel;

namespace USS.StockMarket.Web.ViewModels
{
    public class OrderStatusItem
    {
        public string Status { get; set; }
        public int Count { get; set; }
        public bool IsShown { get; set; }
        public IEnumerable<OrderDetail> data { get; set; }
    }
}
