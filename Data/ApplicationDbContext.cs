using Microsoft.EntityFrameworkCore;
using SorianoPortfolio.Models;

namespace SorianoPortfolio.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Project> Projects => Set<Project>();
        public DbSet<Skill> Skills => Set<Skill>();
        public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();
    }
}
