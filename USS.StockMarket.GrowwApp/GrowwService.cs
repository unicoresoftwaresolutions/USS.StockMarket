using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Text;
using USS.StockMarket.GrowwAppModel;

namespace USS.StockMarket.GrowwApp
{
    public class GrowwService
    {
        GrowwHTTPClient client;
        public GrowwService(GrowwHTTPClient client)
        {
            this.client = client;
        }

        public GrowwService(String ATKey)
        {
            HttpClient client = new HttpClient();
            client.BaseAddress = new("https://api.groww.in/v1/");
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            client.DefaultRequestHeaders.Add("Authorization", $" Bearer {ATKey}");
            client.DefaultRequestHeaders.Add("X-API-VERSION", "1.0");
            this.client = new GrowwHTTPClient(client);
        }
        public async Task<UserDetail> GetDetail()
        {
            var response = await client.GetAsync<UserDetail>("user/detail");
            return response;
        }
        public async Task<UserMargin> GetMargin()
        {
            var response = await client.GetAsync<UserMargin>("margins/detail/user");
            return response;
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
        public async Task<OrderMarginResponse> GetOrderMargin(List<OrderMarginRequest> requests)
        {
            var response = await client.PostAsync<List<OrderMarginRequest>, OrderMarginResponse>($"margins/detail/orders?segment=CASH", requests);
            return response;
        }

        public async Task<OrderCreateResponse> OrderCreate(OrderCreateRequest requests)
        {
            var response = await client.PostAsync<OrderCreateRequest, OrderCreateResponse>($"order/create", requests);
            return response;
        }

        public async Task<OrderModifyResponse> OrderModify(OrderModifyRequest requests)
        {
            var response = await client.PostAsync<OrderModifyRequest, OrderModifyResponse>($"order/modify", requests);
            return response;
        }

        public async Task<OrderCancelResponse> OrderCancel(OrderCancelRequest requests)
        {
            var response = await client.PostAsync<OrderCancelRequest, OrderCancelResponse>($"order/cancel", requests);
            return response;
        }


        public async Task<OrderTradeResponse> OrderTrade(string groww_order_id)
        {
            var response = await client.GetAsync<OrderTradeResponse>($"order/trades/{groww_order_id}?segment=CASH&page=0&page_size=50");
            return response;
        }

        public async Task<OrderStatusResponse> OrderStatus(string groww_order_id)
        {
            var response = await client.GetAsync<OrderStatusResponse>($"order/status/{groww_order_id}?segment=CASH");
            return response;
        }

        public async Task<OrderStatusResponse> OrderStatusByReference(string order_reference_id)
        {
            var response = await client.GetAsync<OrderStatusResponse>($"order/status/reference/{order_reference_id}?segment=CASH");
            return response;
        }

        public async Task<OrderListResponse> OrderList()
        {
            var response = await client.GetAsync<OrderListResponse>($"order/list?segment=CASH&page=0&page_size=100");
            return response;
        }

        public async Task<OrderDetail> OrderDetail(string groww_order_id)
        {
            var response = await client.GetAsync<OrderDetail>($"order/detail/{groww_order_id}?segment=CASH");
            return response;
        }

        public async Task<CandleResponse> Getcandles( string groww_symbol, string start_time, string end_time,string candle_interval = "5minute", string exchange = "NSE")
        {
            var response = await client.GetAsync<CandleResponse>($"historical/candles?segment=CASH&exchange={exchange}&groww_symbol={groww_symbol}&start_time={start_time}&end_time={end_time}&candle_interval={candle_interval}");
            return response;
        }
    }
}
