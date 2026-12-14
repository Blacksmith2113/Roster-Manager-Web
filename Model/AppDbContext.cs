using Microsoft.EntityFrameworkCore;

namespace WebApp.Model {
    public class AppDbContext : DbContext {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {
        }

        public DbSet<Unit> Units => Set<Unit>();
    }
}
