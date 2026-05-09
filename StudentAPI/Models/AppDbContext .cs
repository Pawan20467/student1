using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;


namespace StudentAPI.Models
{
    public class DbContextC : DbContext                                                               
    {
        public DbContextC(DbContextOptions<DbContextC> options) : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }
    }
}
