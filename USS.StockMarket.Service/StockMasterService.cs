
using System.Net.Http.Json;
using System.Runtime.InteropServices.Marshalling;
using USS.Base.Service;
using USS.StockMarket.GrowwAppModel;
using USS.StockMarket.Model;

namespace USS.StockMarket.Service
{
    public class StockMasterService : BaseService<StockMaster>
    {
        public List<StockMaster>  lstStock 
        {
            get;
            set; 
        }
        private readonly MainHTTPClient _http;
        public StockMasterService(MainHTTPClient http): base(http.client)
        {
            _http = http;
        }

        public async Task<UserDetail> GetUserDetail()
        {
            var response = await _http.client.GetFromJsonAsync<UserDetail>("Groww/UserDetail");
            return response;
        }

        public async Task<UserMargin> GetUserMargin()
        {
            var response = await _http.client.GetFromJsonAsync<UserMargin>("Groww/UserMargin");
            return response;
        }

        public async Task<Quote> GetQuote(string exchange, string trading_symbol)
        {
            var response = await _http.client.GetFromJsonAsync<Quote>($"Groww/GetQuote/{exchange}/{trading_symbol}");
            return response;
        }

        public async Task<List<StockMaster>> Search(string searchText)
        {
            var response = await _http.client.GetFromJsonAsync<List<StockMaster>>($"StockMaster/Search/{searchText}");
            return response;
        }

        public async Task<OrderMarginResponse> GetOrderMargin(List<OrderMarginRequest> request)
        {
            var response = await _http.client.PostAsJsonAsync<List<OrderMarginRequest>>("Groww/GetOrderMargin", request);
            var data = await response.Content.ReadFromJsonAsync<OrderMarginResponse>();
            return data;
        }

        public async Task<OrderCreateResponse> OrderCreate(OrderCreateRequest request)
        {
            var response = await _http.client.PostAsJsonAsync<OrderCreateRequest>("Groww/OrderCreate", request);
            var data = await response.Content.ReadFromJsonAsync<OrderCreateResponse>();
            return data;
        }

        public async Task<OrderModifyResponse> OrderModify(OrderModifyRequest request)
        {
            var response = await _http.client.PostAsJsonAsync<OrderModifyRequest>("Groww/OrderModify", request);
            var data = await response.Content.ReadFromJsonAsync<OrderModifyResponse>();
            return data;
        }

        public async Task<OrderCancelResponse> OrderCancel(OrderCancelRequest request)
        {
            var response = await _http.client.PostAsJsonAsync<OrderCancelRequest>("Groww/OrderCancel", request);
            var data = await response.Content.ReadFromJsonAsync<OrderCancelResponse>();
            return data;
        }
        public async Task<OrderTradeResponse> OrderTrade(string groww_order_id)
        {
            var response = await _http.client.GetFromJsonAsync<OrderTradeResponse>($"Groww/OrderTrade/{groww_order_id}");
            return response;
        }
        public async Task<OrderStatusResponse> OrderStatus(string groww_order_id)
        {
            var response = await _http.client.GetFromJsonAsync<OrderStatusResponse>($"Groww/OrderStatus/{groww_order_id}");
            return response;
        }

        public async Task<OrderDetail> OrderDetail(string groww_order_id)
        {
            var response = await _http.client.GetFromJsonAsync<OrderDetail>($"Groww/OrderDetail/{groww_order_id}");
            return response;
        }

        public async Task<OrderStatusResponse> OrderStatusByReference(string order_reference_id)
        {
            var response = await _http.client.GetFromJsonAsync<OrderStatusResponse>($"Groww/OrderStatusByReference/{order_reference_id}");
            return response;
        }

        public async Task<OrderListResponse> OrderList()
        {
            var response = await _http.client.GetFromJsonAsync<OrderListResponse>("Groww/OrderList");
            return response;
        }


    }
}

