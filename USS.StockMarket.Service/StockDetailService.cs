
using USS.Base.Service;
using USS.StockMarket.Model;

namespace USS.StockMarket.Service
{
    public class StockDetailService : BaseService<StockDetail>
    {
        private readonly MainHTTPClient _http;
        public StockDetailService(MainHTTPClient http): base(http.client)
        {
            _http = http;
        }
    }
}
