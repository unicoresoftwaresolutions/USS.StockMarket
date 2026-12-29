using USS.StockMarket.GrowwAppModel;

namespace USS.StockMarket.Web.ViewModels
{
    public class GrowwAcDetail
    {
        public UserMargin userMargin { get; set; }
        public List<OrderDetail> orderList { get; set; }
        public List<OrderStatusItem> orderStatusItems { get; set; }
        public List<OrderItem> orderItems { get; set; }

        public decimal NetPL { get; set; }
    }
}
