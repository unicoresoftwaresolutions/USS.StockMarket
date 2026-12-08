
using USS.Base.Service;
using USS.StockMarket.Model;

namespace USS.StockMarket.Service
{
    public class CustomerService : BaseService<Customer>
    {
        private readonly MainHTTPClient _http;
        public CustomerService(MainHTTPClient http): base(http.client)
        {
            _http = http;
        }
    }
}
