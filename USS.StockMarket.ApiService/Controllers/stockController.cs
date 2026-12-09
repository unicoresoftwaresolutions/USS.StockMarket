
using Microsoft.AspNetCore.Mvc;
using USS.Base.ApiService.Controllers;
using USS.StockMarket.Business.Interface;
using USS.StockMarket.GrowwApp;
using USS.StockMarket.Model;

namespace USS.StockMarket.ApiService.Controllers
{
   
    [ApiController]
    public class StockController : BaseAPIController<Stock>
    {
        readonly User user;
        public StockController(IStockBusiness business,User user) : base(business)
        {
            this.user = user;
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
    }
}
