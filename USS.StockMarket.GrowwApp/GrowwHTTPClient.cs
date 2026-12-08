using System.Net.Http.Json;
using System.Text.Json;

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
    }
}
