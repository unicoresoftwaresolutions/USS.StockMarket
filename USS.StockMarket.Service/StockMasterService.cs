
using System.Net.Http.Json;
using USS.Base.Service;
using USS.StockMarket.GrowwAppModel;
using USS.StockMarket.Model;

namespace USS.StockMarket.Service
{
    public class StockMasterService : BaseService<StockMaster>
    {
        public List<StockMaster> lstStock 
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
            var response = await _http.client.GetFromJsonAsync<UserDetail>("StockMaster/UserDetail");
            return response;
        }

        public async Task<UserMargin> GetUserMargin()
        {
            var response = await _http.client.GetFromJsonAsync<UserMargin>("StockMaster/UserMargin");
            return response;
        }

        public async Task<Quote> GetQuote(string exchange, string trading_symbol)
        {
            var response = await _http.client.GetFromJsonAsync<Quote>($"StockMaster/GetQuote/{exchange}/{trading_symbol}");
            return response;
        }

        public async Task<List<StockMaster>> Search(string searchText)
        {
            var response = await _http.client.GetFromJsonAsync<List<StockMaster>>($"StockMaster/Search/{searchText}");
            return response;
        }   
    }
}
