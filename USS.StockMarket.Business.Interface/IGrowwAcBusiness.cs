
using USS.Base.Business.Interface;
using USS.StockMarket.GrowwAppModel;
using USS.StockMarket.Model;

namespace USS.StockMarket.Business.Interface
{
    public interface IGrowwAcBusiness : IBaseBusiness<GrowwAc>
    {
        public Task<UserDetail> GetUserDetail(Guid growwACId);
        public Task<UserMargin> GetUserMargin(Guid growwACId);
        public Task<OrderListResponse> OrderList(Guid growwACId);
    }
}
