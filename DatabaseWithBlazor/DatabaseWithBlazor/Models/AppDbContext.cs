using Microsoft.EntityFrameworkCore;
namespace DatabaseWithBlazor.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { 
            
        }
        public DbSet<Series> series { get; set; }
    }
}
