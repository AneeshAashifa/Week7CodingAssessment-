using Microsoft.EntityFrameworkCore;
using StudentWebApi.Models;
namespace StudentWebApi.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Student> Students { get; set; }


    }
}
