using EMPCRUD.MODEL;
using Microsoft.EntityFrameworkCore;

namespace EMPCRUD.Dbcontext
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<employee> employees { get; set; }
    }
}
