using Dome4.Models;
using Microsoft.EntityFrameworkCore;

namespace Dome4.Data
{
    public class ApplicationDbContext:DbContext 
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<Employee> Employees { get; set; }

    }
}
