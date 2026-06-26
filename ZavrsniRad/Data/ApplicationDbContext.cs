using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ZavrsniRad.Models;

namespace ZavrsniRad.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
         : base(options)
        {
        }

        public DbSet<Artikl> Artikli { get; set; }
        public DbSet<Inventura> Inventure { get; set; }
        public DbSet<Transakcija> Transakcije { get; set; }
        public DbSet<StavkaInventure> StavkeInventure { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Artikl>().Property
                (a => a.TrenutnoStanje).HasPrecision(18, 2);
            modelBuilder.Entity<StavkaInventure>().Property
                (s => s.OcekivanoStanje).HasPrecision(18, 2);
            modelBuilder.Entity<StavkaInventure>().Property
                (s => s.StvarnoStanje).HasPrecision(18, 2);
        }
    }
}

