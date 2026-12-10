
using System.Net.Http.Json;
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
        public async Task<List<StockDetail>> UpdateLTPAsync()
        {
            var response = await _http.client.GetFromJsonAsync<List<StockDetail>>("StockDetail/UpdateLTP");
            return response;
        }
    }
}
