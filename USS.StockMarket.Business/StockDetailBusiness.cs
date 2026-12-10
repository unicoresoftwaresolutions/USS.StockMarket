
using USS.Base.Business;
using USS.StockMarket.Business.Interface;
using USS.StockMarket.Data.Interface;
using USS.StockMarket.Model;

namespace USS.StockMarket.Business
{
    public class StockDetailBusiness : BaseBusiness<StockDetail>, IStockDetailBusiness
    {
        public IStockDetailData data { get; set; }
        public StockDetailBusiness(IStockDetailData data) : base(data)
        {
            this.data = data;
        }

        public async Task<List<StockDetail>> UpdateLTP()
        {
            var result = await data.UpdateLTP();
            return result;
        }
    }
}
