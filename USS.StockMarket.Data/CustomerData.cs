
using USS.Base.Data;
using USS.StockMarket.Data.Interface;
using USS.StockMarket.Model;

namespace USS.StockMarket.Data
{
    public partial class CustomerData : BaseData<Customer>, ICustomerData
    {
        public CustomerData(MainDBContext dBContext) : base(dBContext)
        {
        }
    }
}
