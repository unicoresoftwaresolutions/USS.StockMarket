using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using USS.StockMarket.GrowwApp;
using USS.StockMarket.GrowwAppModel;

namespace USS.StockMarket.ApiService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GrowwController : ControllerBase
    {
        readonly GrowwService service;
        public GrowwController(GrowwService service)
        {
            this.service = service;
        }
        [HttpGet("UserDetail")]
        public async Task<IActionResult> GetUserDetail()
        {
            var response = await service.GetDetail();
            return Ok(response);
        }

        [HttpGet("UserMargin")]
        public async Task<IActionResult> GetUserMargin()
        {
            var response = await service.GetMargin();
            return Ok(response);
        }

        [HttpGet("GetQuote/{exchange}/{trading_symbol}")]
        public async Task<IActionResult> GetQuote(string exchange, string trading_symbol)
        {
            var response = await service.GetQuote(exchange, trading_symbol);
            return Ok(response);
        }

        [HttpPost("GetOrderMargin")]
        public async Task<IActionResult> GetOrderMargin([FromBody] List<OrderMarginRequest> request)
        {
            var response = await service.GetOrderMargin(request);
            return Ok(response);
        }

        [HttpPost("OrderCreate")]
        public async Task<IActionResult> OrderCreate([FromBody] OrderCreateRequest request)
        {
            var response = await service.OrderCreate(request);
            return Ok(response);
        }

        [HttpPost("OrderModify")]
        public async Task<IActionResult> OrderModify([FromBody] OrderModifyRequest request)
        {
            var response = await service.OrderModify(request);
            return Ok(response);
        }

        [HttpPost("OrderCancel")]
        public async Task<IActionResult> OrderCancel([FromBody] OrderCancelRequest request)
        {
            var response = await service.OrderCancel(request);
            return Ok(response);
        }

        [HttpGet("OrderTrade")]
        public async Task<IActionResult> OrderTrade(string groww_order_id   )
        {
            var response = await service.OrderTrade(groww_order_id);
            return Ok(response);
        }

        [HttpGet("OrderStatus")]
        public async Task<IActionResult> OrderStatus(string groww_order_id)
        {
            var response = await service.OrderStatus(groww_order_id);
            return Ok(response);
        }
        [HttpGet("OrderDetail")]
        public async Task<IActionResult> OrderDetail(string groww_order_id)
        {
            var response = await service.OrderDetail(groww_order_id);
            return Ok(response);
        }
        
        [HttpGet("Getcandles/{groww_symbol}/{start_time}/{end_time}/{candle_interval}/{exchange}")]
        public async Task<IActionResult> Getcandles(string groww_symbol, string start_time, string end_time, string candle_interval = "5minute", string exchange = "NSE")
        {
            var response = await service.Getcandles(groww_symbol, start_time, end_time, candle_interval, exchange);
            return Ok(response);
        }

        [HttpGet("OrderStatusByReference")]
        public async Task<IActionResult> OrderStatusByReference(string order_reference_id)
        {
            var response = await service.OrderStatusByReference(order_reference_id);
            return Ok(response);
        }


        [HttpGet("OrderList")]
        public async Task<IActionResult> OrderList()
        {
            var response = await service.OrderList();
            return Ok(response);
        }

        [HttpPost]
        public string Post([FromBody] GrowwRequest request, GrowwHTTPClient httpclient)
        {
            if (request.type == "get")
            {
                var response = httpclient.client.GetAsync(request.req).Result;
                var data = response.Content.ReadAsStringAsync().Result;
                return data;
            }
            else if (request.type == "post")
            {
                var content = new StringContent(request.data, System.Text.Encoding.UTF8, "application/json");
                var response = httpclient.client.PostAsync(request.req, content).Result;
                var data = response.Content.ReadAsStringAsync().Result;
                return data;
            }
            else
            {
                return $"Invalid request type: {request.type}";
            }
        }

        public class GrowwRequest
        {
            public string req { get; set; }
            public string data { get; set; }
            public string type { get; set; }
        }
    }
}
