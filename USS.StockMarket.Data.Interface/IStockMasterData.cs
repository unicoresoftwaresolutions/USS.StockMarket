
using USS.Base.Data.Interface;
using USS.StockMarket.Model;

namespace USS.StockMarket.Data.Interface
{
    public interface IStockMasterData : IBaseData<StockMaster>
    {
        Task<List<StockMaster>> Search(string searchText); 
    }
}
