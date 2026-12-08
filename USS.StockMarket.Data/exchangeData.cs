
using USS.Base.Data;
using USS.StockMarket.Data.Interface;
using USS.StockMarket.Model;

namespace USS.StockMarket.Data
{
    public partial class ExchangeData : BaseData<Exchange>, IExchangeData
    {
        public ExchangeData(MainDBContext dBContext) : base(dBContext)
        {
        }
    }
}
