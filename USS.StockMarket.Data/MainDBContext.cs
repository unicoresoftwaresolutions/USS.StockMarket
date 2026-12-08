using Microsoft.EntityFrameworkCore;
using USS.StockMarket.Model;

namespace USS.StockMarket.Data
{
    public class MainDBContext : DbContext
    {
        public MainDBContext(DbContextOptions<MainDBContext> options)
            : base(options)
        {

        }


    }
}
