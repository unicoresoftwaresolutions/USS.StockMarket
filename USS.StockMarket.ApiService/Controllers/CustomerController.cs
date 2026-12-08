
using Microsoft.AspNetCore.Mvc;
using USS.Base.ApiService.Controllers;
using USS.StockMarket.Business.Interface;
using USS.StockMarket.Model;

namespace USS.StockMarket.ApiService.Controllers
{
   
    [ApiController]
    public class CustomerController : BaseAPIController<Customer>
    {
        public CustomerController(ICustomerBusiness business) : base(business)
        {
        }
    }
}
