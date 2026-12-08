
using USS.Base.Service;
using USS.StockMarket.Model;

namespace USS.StockMarket.Service
{
    public class InstrumentService : BaseService<Instrument>
    {
        private readonly MainHTTPClient _http;
        public InstrumentService(MainHTTPClient http): base(http.client)
        {
            _http = http;
        }
    }
}
