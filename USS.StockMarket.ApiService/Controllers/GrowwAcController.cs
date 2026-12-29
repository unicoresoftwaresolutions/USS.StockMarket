
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
using USS.Base.ApiService.Controllers;
using USS.StockMarket.Business.Interface;
using USS.StockMarket.Model;

namespace USS.StockMarket.ApiService.Controllers
{
   
    [ApiController]
    public class GrowwAcController : BaseAPIController<GrowwAc>
    {
        readonly IGrowwAcBusiness _business;
        public GrowwAcController(IGrowwAcBusiness business) : base(business)
        {
            _business = business;
        }


        [HttpGet("GetUserDetail/{growwACId}")]
        public async Task<IActionResult> GetUserDetail(Guid growwACId)
        {
            var userDetail = await _business.GetUserDetail(growwACId);
            return Ok(userDetail);
        }

        [HttpGet("GetUserMargin/{growwACId}")]
        public async Task<IActionResult> GetUserMargin(Guid growwACId)
        {
            var userMargin = await _business.GetUserMargin(growwACId);
            return Ok(userMargin);
        }

        [HttpGet("OrderList/{growwACId}")]
        public async Task<IActionResult> OrderList(Guid growwACId)
        {
            var orderList = await _business.OrderList(growwACId);
            return Ok(orderList);
        }
    }
}
