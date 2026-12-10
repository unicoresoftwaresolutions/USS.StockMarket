
using Microsoft.EntityFrameworkCore;
using USS.Base.Data;
using USS.StockMarket.Data.Interface;
using USS.StockMarket.GrowwApp;
using USS.StockMarket.Model;

namespace USS.StockMarket.Data
{
    public partial class StockDetailData : BaseData<StockDetail>, IStockDetailData
    {
        private readonly MainDBContext dBContext;
        private readonly LiveData liveData;
        public StockDetailData(MainDBContext dBContext, LiveData liveData) : base(dBContext)
        {
            this.dBContext = dBContext;
            this.liveData = liveData;
        }

        public async Task<List<StockDetail>> UpdateLTP()
        {
            int count = dBContext.StockDetail.Count();
            int pageSize = 10;
            int pageNo = 0;
            int totalPages = (int)Math.Ceiling((double)count / pageSize) ;
            for(pageNo = 0; pageNo < totalPages; pageNo++)
            {
                var lstStockDetail = dBContext.StockDetail.OrderBy(x => x.groww_symbol).Skip(pageNo * pageSize).Take(pageSize).ToList();
                string stockSymbols = string.Join(",", lstStockDetail.Select(x => x.groww_symbol));                
                string response = liveData.GetLTP(stockSymbols);

            }

            var result = await dBContext.StockDetail.ToListAsync();
            return result;
        }
    }
}
