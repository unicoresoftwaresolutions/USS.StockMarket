
using USS.Base.Business;
using USS.StockMarket.Business.Interface;
using USS.StockMarket.Data.Interface;
using USS.StockMarket.Model;

namespace USS.StockMarket.Business
{
    public class CustomerBusiness : BaseBusiness<Customer>, ICustomerBusiness
    {
        public CustomerBusiness(ICustomerData data) : base(data)
        {

        }
    }
}
