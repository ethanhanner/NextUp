using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using NextUp.API.Models.Domain;

namespace NextUp.API.Data
{
    public class ApplicationDbContext : IdentityDbContext<AppUser>
    {
        public DbSet<UserProfile> UserProfiles { get; set; }
        public DbSet<Image> Images { get; set; }
        public DbSet<Genre> Genres { get; set; }
        public DbSet<Platform> Platforms { get; set; }
        public DbSet<AgeRating> AgeRatings { get; set; }
        public DbSet<Game> Games { get; set; }

        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<UserProfile>()
                .HasOne(u => u.ProfileImage)
                .WithOne()
                .HasForeignKey<UserProfile>(u => u.ProfileImageId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Platform>()
                .HasOne(p => p.LogoImage)
                .WithOne()
                .HasForeignKey<Platform>(p => p.LogoId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Game>()
                .HasMany(g => g.Genres)
                .WithMany(g => g.Games);

            modelBuilder.Entity<Game>()
                .HasMany(g => g.Platforms)
                .WithMany(g => g.Games);

            modelBuilder.Entity<Game>()
                .HasOne(g => g.CoverArt)
                .WithOne()
                .HasForeignKey<Game>(g => g.CoverArtId)
                .OnDelete(DeleteBehavior.SetNull)
                .IsRequired(false);

            modelBuilder.Entity<Game>()
                .HasOne(g => g.Rating)
                .WithMany()
                .HasForeignKey(g => g.AgeRatingId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();
        }
    }
}
