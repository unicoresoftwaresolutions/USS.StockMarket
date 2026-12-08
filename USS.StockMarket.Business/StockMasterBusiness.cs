
using USS.Base.Business;
using USS.StockMarket.Business.Interface;
using USS.StockMarket.Data.Interface;
using USS.StockMarket.Model;

namespace USS.StockMarket.Business
{
    public class StockMasterBusiness : BaseBusiness<StockMaster>, IStockMasterBusiness
    {
        public StockMasterBusiness(IStockMasterData data) : base(data)
        {

        }
    }
}
