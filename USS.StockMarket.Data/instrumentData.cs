
using USS.Base.Data;
using USS.StockMarket.Data.Interface;
using USS.StockMarket.Model;

namespace USS.StockMarket.Data
{
    public partial class InstrumentData : BaseData<Instrument>, IInstrumentData
    {
        public InstrumentData(MainDBContext dBContext) : base(dBContext)
        {
        }
    }
}
