
using USS.Base.Business.Interface;
using USS.StockMarket.Model;

namespace USS.StockMarket.Business.Interface
{
    public interface IStockDetailBusiness : IBaseBusiness<StockDetail>
    {
        Task<List<StockDetail>> UpdateLTP();
    }
}
