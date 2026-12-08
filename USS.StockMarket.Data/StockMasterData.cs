
using USS.Base.Data;
using USS.StockMarket.Data.Interface;
using USS.StockMarket.Model;

namespace USS.StockMarket.Data
{
    public partial class StockMasterData : BaseData<StockMaster>, IStockMasterData
    {
        public StockMasterData(MainDBContext dBContext) : base(dBContext)
        {
        }
    }
}
