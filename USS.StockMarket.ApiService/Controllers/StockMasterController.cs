
using Microsoft.AspNetCore.Mvc;
using USS.Base.ApiService.Controllers;
using USS.StockMarket.Business.Interface;
using USS.StockMarket.GrowwApp;
using USS.StockMarket.Model;

namespace USS.StockMarket.ApiService.Controllers
{
   
    [ApiController]
    public class StockMasterController : BaseAPIController<StockMaster>
    {
        readonly User user;
        readonly LiveData liveData;
        readonly IStockMasterBusiness business;
        public StockMasterController(IStockMasterBusiness business, User user, LiveData liveData) : base(business)
        {
            this.business = business;
            this.user = user;
            this.liveData = liveData;
        }

        [HttpGet("UserDetail")]
        public async Task<IActionResult> GetUserDetail()
        {
            var response = await user.GetDetail();
            return Ok(response);
        }

        [HttpGet("UserMargin")]
        public async Task<IActionResult> GetUserMargin()
        {
            var response = await user.GetMargin();
            return Ok(response);
        }

        [HttpGet("GetQuote/{exchange}/{trading_symbol}")]
        public async Task<IActionResult> GetQuote(string exchange, string trading_symbol)
        {
            var response = await liveData.GetQuote(exchange, trading_symbol);
            return Ok(response);
        }

        [HttpGet("Search/{searchText}")]
        public async Task<IActionResult> Search(string searchText)
        {
            var response = await business.Search(searchText);
            return Ok(response);
        }

    }
}
