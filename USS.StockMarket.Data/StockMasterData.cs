
using Microsoft.EntityFrameworkCore;
using USS.Base.Data;
using USS.StockMarket.Data.Interface;
using USS.StockMarket.Model;

namespace USS.StockMarket.Data
{
    public partial class StockMasterData : BaseData<StockMaster>, IStockMasterData
    {
        readonly MainDBContext dBContext;
        public StockMasterData(MainDBContext dBContext) : base(dBContext)
        {
            this.dBContext = dBContext;
        }

        public async Task<List<StockMaster>> Search(string searchText)
        {
            return await dBContext.StockMaster.Where(x=> x.name.Contains(searchText) || x.trading_symbol.Contains(searchText)).ToListAsync();
        }
    }
}
