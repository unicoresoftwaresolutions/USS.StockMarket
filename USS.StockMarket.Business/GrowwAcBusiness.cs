
using USS.Base.Business;
using USS.StockMarket.Business.Interface;
using USS.StockMarket.Data.Interface;
using USS.StockMarket.GrowwAppModel;
using USS.StockMarket.Model;

namespace USS.StockMarket.Business
{
    public class GrowwAcBusiness : BaseBusiness<GrowwAc>, IGrowwAcBusiness
    {
        readonly IGrowwAcData _data;
        public GrowwAcBusiness(IGrowwAcData data) : base(data)
        {
            _data = data;
        }

        public async Task<UserDetail> GetUserDetail(Guid growwACId)
        {
            return await _data.GetUserDetail(growwACId);
        }

        public async Task<UserMargin> GetUserMargin(Guid growwACId)
        {
            return await _data.GetUserMargin(growwACId);
        }

        public async Task<OrderListResponse> OrderList(Guid growwACId)
        {
            return await _data.OrderList(growwACId);
        }
    }
}
