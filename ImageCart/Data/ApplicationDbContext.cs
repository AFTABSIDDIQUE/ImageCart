using ImageCart.Model;
using Microsoft.EntityFrameworkCore;

namespace ImageCart.Data
{
    public class ApplicationDbContext: DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<Image>Images { get; set; }
    }
}
