
using USS.Base.Service;
using USS.StockMarket.Model;

namespace USS.StockMarket.Service
{
    public class StockMasterService : BaseService<StockMaster>
    {
        private readonly MainHTTPClient _http;
        public StockMasterService(MainHTTPClient http): base(http.client)
        {
            _http = http;
        }
    }
}
