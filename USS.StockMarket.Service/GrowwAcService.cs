
using USS.Base.Service;
using USS.StockMarket.Model;

namespace USS.StockMarket.Service
{
    public class GrowwAcService : BaseService<GrowwAc>
    {
        private readonly MainHTTPClient _http;
        public GrowwAcService(MainHTTPClient http): base(http.client)
        {
            _http = http;
        }
    }
}
