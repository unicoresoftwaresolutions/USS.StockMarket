
using USS.Base.Data;
using USS.StockMarket.Data.Interface;
using USS.StockMarket.Model;

namespace USS.StockMarket.Data
{
    public partial class GrowwAcData : BaseData<GrowwAc>, IGrowwAcData
    {
        public GrowwAcData(MainDBContext dBContext) : base(dBContext)
        {
        }
    }
}
