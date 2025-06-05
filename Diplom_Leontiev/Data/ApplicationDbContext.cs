using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Diplom_Leontiev.Data.Models;

namespace Diplom_Leontiev.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Client> Clients { get; set; } = default!;
        public DbSet<Workers> Workers { get; set; } = default!;
        public DbSet<Provider> Providers { get; set; } = default!;
        public DbSet<Service> Services { get; set; } = default!;
        public DbSet<Storage> Storages { get; set; } = default!;
        public DbSet<Kvalification> Kvalification { get; set; } = default!;
        public DbSet<Article> Articles { get; set; } = default!;
        public DbSet<Tires> Tires { get; set; } = default!;
        public DbSet<Wheels> Wheels { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
        }
    }
}