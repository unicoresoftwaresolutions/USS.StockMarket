
using USS.Base.Business.Interface;
using USS.StockMarket.Model;

namespace USS.StockMarket.Business.Interface
{
    public interface IStockMasterBusiness : IBaseBusiness<StockMaster>
    {
        Task<List<StockMaster>> Search(string searchText);
    }
}
