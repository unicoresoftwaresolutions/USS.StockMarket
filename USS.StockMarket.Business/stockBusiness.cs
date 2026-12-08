
using USS.Base.Business;
using USS.StockMarket.Business.Interface;
using USS.StockMarket.Data.Interface;
using USS.StockMarket.Model;

namespace USS.StockMarket.Business
{
    public class StockBusiness : BaseBusiness<Stock>, IStockBusiness
    {
        public StockBusiness(IStockData data) : base(data)
        {

        }
    }
}
