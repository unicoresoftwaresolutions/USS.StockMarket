
using USS.Base.Service;
using USS.StockMarket.Model;

namespace USS.StockMarket.Service
{
    public class ExchangeService : BaseService<Exchange>
    {
        private readonly MainHTTPClient _http;
        public ExchangeService(MainHTTPClient http): base(http.client)
        {
            _http = http;
        }
    }
}
