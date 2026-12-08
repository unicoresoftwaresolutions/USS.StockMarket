
using USS.Base.Data;
using USS.StockMarket.Data.Interface;
using USS.StockMarket.Model;

namespace USS.StockMarket.Data
{
    public partial class StockData : BaseData<Stock>, IStockData
    {
        public StockData(MainDBContext dBContext) : base(dBContext)
        {
        }
    }
}
