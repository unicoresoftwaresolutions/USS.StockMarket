
using System.Net.Http.Json;
using USS.Base.Service;
using USS.StockMarket.GrowwAppModel;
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

        public async Task<UserMargin> GetUserMargin(Guid growwACId)
        {
            var response = await _http.client.GetFromJsonAsync<UserMargin>($"GrowwAc/GetUserMargin/{growwACId}");
            return response;
        }

        public async Task<OrderListResponse> GetOrderList(Guid growwACId)
        {
            var response = await _http.client.GetFromJsonAsync<OrderListResponse>($"GrowwAc/OrderList/{growwACId}");
            return response;
        }
    }
}
