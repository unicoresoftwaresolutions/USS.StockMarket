

using USS.Base.Model;

namespace USS.StockMarket.Model
{
    public partial class GrowwAc : BaseEntityModel
    {
        public string Code { get; set; }
        public string EMailId { get; set; }
        public string PhoneNo { get; set; }
        public string ATKey { get; set; }
        public DateTime ExpireAt { get; set; }

    }
}
