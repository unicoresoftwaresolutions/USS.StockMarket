
using USS.Base.Data.Interface;
using USS.StockMarket.Model;

namespace USS.StockMarket.Data.Interface
{
    public interface IStockMasterData : IBaseData<StockMaster>
    {
        List<StockMaster> Search(string searchText); 
    }
}
