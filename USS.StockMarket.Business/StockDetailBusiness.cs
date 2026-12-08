
using USS.Base.Business;
using USS.StockMarket.Business.Interface;
using USS.StockMarket.Data.Interface;
using USS.StockMarket.Model;

namespace USS.StockMarket.Business
{
    public class StockDetailBusiness : BaseBusiness<StockDetail>, IStockDetailBusiness
    {
        public StockDetailBusiness(IStockDetailData data) : base(data)
        {

        }
    }
}
