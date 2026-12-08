
using Microsoft.AspNetCore.Mvc;
using USS.Base.ApiService.Controllers;
using USS.StockMarket.Business.Interface;
using USS.StockMarket.Model;

namespace USS.StockMarket.ApiService.Controllers
{
   
    [ApiController]
    public class InstrumentController : BaseAPIController<Instrument>
    {
        public InstrumentController(IInstrumentBusiness business) : base(business)
        {
        }
    }
}
