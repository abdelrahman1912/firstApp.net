using Microsoft.EntityFrameworkCore;
using testcoreapp.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace testcoreapp.Data
{
    public class AppDbContext : IdentityDbContext<IdentityUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Items> items { get; set; }
        public DbSet<Employee> emp { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            var userid=Guid.NewGuid().ToString();
            var adminid=Guid.NewGuid().ToString();
            builder.Entity<Items>()
                .Property(x => x.Price)
                .HasPrecision(18, 2);

            builder.Entity<IdentityRole>().HasData(
                new IdentityRole
                {
                    Id = "1",
                    Name = "Admin",
                    NormalizedName = "admin",
                    ConcurrencyStamp = "1"
                },
                new IdentityRole
                {
                    Id = "2",
                    Name = "User",
                    NormalizedName = "user",
                    ConcurrencyStamp = "2"
                } );


                base.OnModelCreating(builder);

            
        }
    }
}