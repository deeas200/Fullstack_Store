using Fullstack_001.Models.DomainModels.ProductAggregates;
using Microsoft.EntityFrameworkCore;

namespace Fullstack_001.Models.DBContext
{
    public class StoreContext:DbContext
    {
        public StoreContext(DbContextOptions<StoreContext> options)
          : base(options)
        {
        }
        public DbSet<Product> Products { get; set; }
    }
}
