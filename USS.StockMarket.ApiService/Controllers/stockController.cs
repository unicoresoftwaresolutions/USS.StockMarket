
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
        public StockController(IStockBusiness business) : base(business)
        {
            
        }

       

    }
}
