
using System.Net.Http.Headers;
using System.Threading.Tasks.Dataflow;
using USS.Base.Data;
using USS.StockMarket.Data.Interface;
using USS.StockMarket.GrowwApp;
using USS.StockMarket.GrowwAppModel;
using USS.StockMarket.Model;

namespace USS.StockMarket.Data
{
    public partial class GrowwAcData : BaseData<GrowwAc>, IGrowwAcData
    {
        static Dictionary<Guid,GrowwService> growwServices = new Dictionary<Guid,GrowwService>();

        readonly MainDBContext dBContext;
        public GrowwAcData(MainDBContext dBContext) : base(dBContext)
        {
            this.dBContext = dBContext;
        }

        public async Task<UserDetail> GetUserDetail(Guid growwACId)
        {
            var serive = GetGrowwService(growwACId);
            var userDetail = await serive.GetDetail();
            return userDetail;
        }

        public async Task<UserMargin> GetUserMargin(Guid growwACId)
        {
            var serive = GetGrowwService(growwACId);
            var userMargin = await serive.GetMargin();
            return userMargin;
        }

        public async Task<OrderListResponse> OrderList(Guid growwACId)
        {
            var serive = GetGrowwService(growwACId);
            var orderList = await serive.OrderList();
            return orderList;
        }

        GrowwService GetGrowwService(Guid growwAcId)
        {
            if (!growwServices.ContainsKey(growwAcId))
            {
                var growwAc = dBContext.GrowwAc.FirstOrDefault(x => x.Id == growwAcId);
                if(growwAc == null)
                {
                    throw new Exception($"GrowwAc with Id {growwAcId} not found.");
                }
                growwServices.Add(growwAcId, new GrowwService(growwAc.ATKey));
            }
            return growwServices[growwAcId];
        }

    }
}
