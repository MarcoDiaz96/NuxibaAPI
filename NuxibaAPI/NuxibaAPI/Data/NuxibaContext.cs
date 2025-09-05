using Microsoft.EntityFrameworkCore;
using NuxibaAPI.Models;

namespace NuxibaAPI.Data
{
    public class NuxibaContext : DbContext
    {
        public NuxibaContext(DbContextOptions<NuxibaContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Login> Logins { get; set; }
        public DbSet<Area> Areas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>().HasKey(u => u.User_id);
            modelBuilder.Entity<Area>().HasKey(a => a.IDArea);
            modelBuilder.Entity<Login>().HasKey(l => l.Id);

            // Opcional: longitudes por Fluent API (ya tienes [MaxLength] en AreaName)
            modelBuilder.Entity<User>().Property(p => p.Login).HasMaxLength(100);
            modelBuilder.Entity<User>().Property(p => p.Nombres).HasMaxLength(100);
            modelBuilder.Entity<User>().Property(p => p.ApellidoPaterno).HasMaxLength(100);
            modelBuilder.Entity<User>().Property(p => p.ApellidoMaterno).HasMaxLength(100);
        }
    }
}
