
using USS.Base.Data;
using USS.StockMarket.Data.Interface;
using USS.StockMarket.Model;

namespace USS.StockMarket.Data
{
    public partial class StockMasterData : BaseData<StockMaster>, IStockMasterData
    {
        readonly MainDBContext dBContext;
        public StockMasterData(MainDBContext dBContext) : base(dBContext)
        {
            this.dBContext = dBContext;
        }

        public List<StockMaster> Search(string searchText)
        {
            return dBContext.StockMaster.Where(x=> x.name.Contains(searchText) || x.trading_symbol.Contains(searchText)).ToList();
        }
    }
}
