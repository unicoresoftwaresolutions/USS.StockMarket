
using System.Net.Http.Json;
using USS.Base.Service;
using USS.StockMarket.GrowwAppModel;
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
        public async Task<UserDetail> GetUserDetail()
        {
            var response = await _http.client.GetFromJsonAsync<UserDetail>("Stock/UserDetail");
            return response;
        }

        public async Task<UserMargin> GetUserMargin()
        {
            var response = await _http.client.GetFromJsonAsync<UserMargin>("Stock/UserMargin");
            return response;
        }
    }
}
