
using USS.Base.Data.Interface;
using USS.StockMarket.Model;
using USS.StockMarket.GrowwAppModel;
namespace USS.StockMarket.Data.Interface
{
    public interface IGrowwAcData : IBaseData<GrowwAc>
    {
        public Task<UserDetail> GetUserDetail(Guid growwACId);
        public Task<UserMargin> GetUserMargin(Guid growwACId);
        public Task<OrderListResponse> OrderList(Guid growwACId);
    }
}
