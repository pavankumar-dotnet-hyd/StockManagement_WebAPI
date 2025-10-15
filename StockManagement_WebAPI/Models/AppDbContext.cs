using Microsoft.EntityFrameworkCore;

namespace StockManagement_WebAPI.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Peripheral> Peripheral { get; set; }
    }
}
