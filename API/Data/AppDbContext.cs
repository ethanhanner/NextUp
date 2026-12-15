using API.Models.Domain;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace API.Data
{
    public class AppDbContext : IdentityDbContext<AppUser>
    {
        public DbSet<Profile> Profiles { get; set; }
        public DbSet<Image> Images { get; set; }

        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Profile>()
                .HasOne(u => u.ProfileImage)
                .WithOne()
                .HasForeignKey<Profile>(u => u.ProfileImageId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
