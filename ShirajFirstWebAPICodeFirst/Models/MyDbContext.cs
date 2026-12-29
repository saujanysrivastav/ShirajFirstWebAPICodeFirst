using Microsoft.EntityFrameworkCore;

namespace ShirajFirstWebAPICodeFirst.Models
{
    public class MyDbContext:DbContext
    {
        public MyDbContext()
        {
        }

        public MyDbContext(DbContextOptions<MyDbContext> options) : base(options)
        {
        }
        public DbSet<Employee> Employees { get; set; }

        public DbSet<User> Users { get; set; }


    }
}
