
using USS.Base.Business;
using USS.StockMarket.Business.Interface;
using USS.StockMarket.Data.Interface;
using USS.StockMarket.Model;

namespace USS.StockMarket.Business
{
    public class InstrumentBusiness : BaseBusiness<Instrument>, IInstrumentBusiness
    {
        public InstrumentBusiness(IInstrumentData data) : base(data)
        {

        }
    }
}
