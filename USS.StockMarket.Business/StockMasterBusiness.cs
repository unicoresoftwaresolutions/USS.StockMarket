
using USS.Base.Business;
using USS.StockMarket.Business.Interface;
using USS.StockMarket.Data.Interface;
using USS.StockMarket.Model;

namespace USS.StockMarket.Business
{
    public class StockMasterBusiness : BaseBusiness<StockMaster>, IStockMasterBusiness
    {
        readonly IStockMasterData _data;
        public StockMasterBusiness(IStockMasterData data) : base(data)
        {
            _data = data;
        }

        public List<StockMaster> Search(string searchText)
        {
            return _data.Search(searchText);
        }
    }
}
