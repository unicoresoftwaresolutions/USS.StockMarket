using System;
using System.Collections.Generic;
using System.Text;
using USS.StockMarket.GrowwAppModel;

namespace USS.StockMarket.GrowwApp
{
    public class LiveData
    {
        GrowwHTTPClient client;
        public LiveData(GrowwHTTPClient client)
        {
            this.client = client;
        }

        public string GetLTP(string stockSymbol)
        {
            var response = client.GetData($"live-data/ltp?segment=CASH&exchange_symbols={stockSymbol}").Result;
            return response;
        }

        public async Task<Quote> GetQuote(string exchange, string trading_symbol)
        {
            var response = await client.GetAsync<Quote>($"live-data/quote?segment=CASH&exchange={exchange}&trading_symbol={trading_symbol}");
            return response;
        }
    }
}
