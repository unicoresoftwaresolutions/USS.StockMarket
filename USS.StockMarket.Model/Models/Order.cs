

using USS.Base.Model;

namespace USS.StockMarket.Model
{
    public partial class Order : BaseEntityModel
    {

        public Guid GroupAcId { get; set; }
        public DateOnly OrderDate { get; set; }
    
    
    
    }
}
