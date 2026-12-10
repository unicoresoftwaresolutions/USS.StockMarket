
using Microsoft.AspNetCore.Mvc;
using USS.Base.ApiService.Controllers;
using USS.StockMarket.Business.Interface;
using USS.StockMarket.Model;

namespace USS.StockMarket.ApiService.Controllers
{
   
    [ApiController]
    public class StockDetailController : BaseAPIController<StockDetail>
    {
        private readonly IStockDetailBusiness business;
        public StockDetailController(IStockDetailBusiness business) : base(business)
        {
            this.business = business;
        }

        [HttpGet("UpdateLTP")]
        public async Task<IActionResult> UpdateLTP()
        {
            var response = business.UpdateLTP();
            return Ok(response);
        }
    }
}
