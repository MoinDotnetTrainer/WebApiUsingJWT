using Microsoft.EntityFrameworkCore;

namespace WebApiUsingJWT.Models
{
    public class AppDb : DbContext
    {
        public AppDb(DbContextOptions<AppDb> options) : base(options) { }

        public DbSet<Users> Users { get; set; }

    }
}
