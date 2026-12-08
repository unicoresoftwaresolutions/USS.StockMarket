
using USS.Base.Business;
using USS.StockMarket.Business.Interface;
using USS.StockMarket.Data.Interface;
using USS.StockMarket.Model;

namespace USS.StockMarket.Business
{
    public class ExchangeBusiness : BaseBusiness<Exchange>, IExchangeBusiness
    {
        public ExchangeBusiness(IExchangeData data) : base(data)
        {

        }
    }
}
