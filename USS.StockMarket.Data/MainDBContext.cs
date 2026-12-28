
using Microsoft.EntityFrameworkCore;
using USS.StockMarket.Model;

namespace USS.StockMarket.Data
{
    public partial class MainDBContext : DbContext
    {
        public MainDBContext(DbContextOptions<MainDBContext> options)
            : base(options)
        {

        }

        public DbSet<Customer> Customer { get; set; }
        public DbSet<Exchange> Exchange { get; set; }
        public DbSet<GrowwAc> GrowwAc { get; set; }
        public DbSet<Instrument> Instrument { get; set; }
        public DbSet<Order> Order { get; set; }
        public DbSet<Stock> Stock { get; set; }
        public DbSet<StockDetail> StockDetail { get; set; }
        public DbSet<StockMaster> StockMaster { get; set; }
    
    }
}
