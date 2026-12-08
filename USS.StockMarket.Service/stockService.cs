
using USS.Base.Service;
using USS.StockMarket.Model;

namespace USS.StockMarket.Service
{
    public class StockService : BaseService<Stock>
    {
        private readonly MainHTTPClient _http;
        public StockService(MainHTTPClient http): base(http.client)
        {
            _http = http;
        }
    }
}
