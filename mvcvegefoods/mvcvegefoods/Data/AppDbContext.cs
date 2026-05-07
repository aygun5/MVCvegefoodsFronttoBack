using Microsoft.EntityFrameworkCore;
using mvcvegefoods.Models;

namespace mvcvegefoods.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<HomeInfo> HomeInfos { get; set; }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    }
}
