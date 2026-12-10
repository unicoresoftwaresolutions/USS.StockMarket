using System.Net.Http.Json;
using System.Text.Json;
using static System.Net.WebRequestMethods;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace USS.StockMarket.GrowwApp
{
    public class GrowwHTTPClient
    {
        public readonly HttpClient client;
        public GrowwHTTPClient(HttpClient client)
        {
            this.client = client;
        }

        public async Task<T> GetAsync<T>(string url)
        {
            var response = await client.GetFromJsonAsync<GrowwResponse<T>>(url);
            return response.payload;            
        }
        public async Task<string> GetData(string url)
        {
            using var response = await client.GetAsync(url);
            var responseBody = await response.Content.ReadAsStringAsync();
            return responseBody;
        }

        public async Task<TRes> PostAsync<TReq,TRes>(string url, TReq data)
        {
            var response = await client.PostAsJsonAsync(url, data);
            var responseBody = await response.Content.ReadFromJsonAsync<GrowwResponse<TRes>>();
            return responseBody.payload;
        }
    }
}
