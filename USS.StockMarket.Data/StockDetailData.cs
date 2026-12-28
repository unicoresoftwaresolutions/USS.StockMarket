
using USS.Base.Data;
using USS.StockMarket.Data.Interface;
using USS.StockMarket.Model;

namespace USS.StockMarket.Data
{
    public partial class StockDetailData : BaseData<StockDetail>, IStockDetailData
    {
        public StockDetailData(MainDBContext dBContext) : base(dBContext)
        {
        }
    }
}
