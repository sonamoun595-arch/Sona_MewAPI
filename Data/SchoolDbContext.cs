
using Microsoft.EntityFrameworkCore;
using Sona_NewAPI.Data;


namespace SchoolApp.Data {
    public class SchoolDbContext : DbContext {
        public SchoolDbContext(DbContextOptions<SchoolDbContext> options) : base(options) { }
        public DbSet<Students> Students => Set<Students>();
    }
}
