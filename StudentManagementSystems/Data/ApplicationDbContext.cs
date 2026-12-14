using Microsoft.EntityFrameworkCore;
using StudentManagementSystems.Models;

namespace StudentManagementSystems.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Students> Students { get; set; }
    }
}
