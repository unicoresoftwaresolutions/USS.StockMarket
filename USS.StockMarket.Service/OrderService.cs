
using USS.Base.Service;
using USS.StockMarket.Model;

namespace USS.StockMarket.Service
{
    public class OrderService : BaseService<Order>
    {
        private readonly MainHTTPClient _http;
        public OrderService(MainHTTPClient http): base(http.client)
        {
            _http = http;
        }
    }
}
