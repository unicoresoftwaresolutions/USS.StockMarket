
using USS.Base.Data;
using USS.StockMarket.Data.Interface;
using USS.StockMarket.Model;

namespace USS.StockMarket.Data
{
    public partial class OrderData : BaseData<Order>, IOrderData
    {
        public OrderData(MainDBContext dBContext) : base(dBContext)
        {
        }
    }
}
