
using USS.Base.Business;
using USS.StockMarket.Business.Interface;
using USS.StockMarket.Data.Interface;
using USS.StockMarket.Model;

namespace USS.StockMarket.Business
{
    public class GrowwAcBusiness : BaseBusiness<GrowwAc>, IGrowwAcBusiness
    {
        public GrowwAcBusiness(IGrowwAcData data) : base(data)
        {

        }
    }
}
