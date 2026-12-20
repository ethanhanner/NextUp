using API.Models.Domain;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace API.Data
{
    public class AppDbContext : IdentityDbContext<AppUser>
    {
        public DbSet<Profile> Profiles { get; set; }
        public DbSet<Image> Images { get; set; }
        public DbSet<EsrbRating> EsrbRatings { get; set; }
        public DbSet<Game> Games { get; set; }
        public DbSet<Genre> Genres { get; set; }
        public DbSet<Platform> Platforms { get; set; }
        public DbSet<BacklogEntry> BacklogEntries { get; set; }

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

            builder.Entity<Game>(entity =>
            {
                entity.HasIndex(g => g.IgdbId)
                    .IsUnique();

                entity.HasMany(g => g.Platforms)
                    .WithMany();

                entity.HasMany(g => g.Genres)
                    .WithMany();

                // Optional CoverArt (Image) relationship
                entity.HasOne(g => g.CoverArt)
                    .WithOne()
                    .HasForeignKey<Game>(g => g.CoverArtId)
                    .OnDelete(DeleteBehavior.SetNull)
                    .IsRequired(false);

                // Required EsrbRating relationship
                entity.HasOne(g => g.EsrbRating)
                    .WithMany()
                    .HasForeignKey(g => g.EsrbRatingId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .IsRequired();
            });

            builder.Entity<BacklogEntry>(entity =>
            {
                // Required User relationship
                entity.HasOne(b => b.User)
                    .WithMany()
                    .HasForeignKey(b => b.UserId)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Cascade);

                // Required Game relationship
                entity.HasOne(b => b.Game)
                    .WithMany()
                    .HasForeignKey(b => b.GameId)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Restrict);

                // Optional Platform relationship
                entity.HasOne(b => b.Platform)
                    .WithMany()
                    .HasForeignKey(b => b.PlatformId)
                    .IsRequired(false)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            builder.Entity<EsrbRating>()
                .HasIndex(r => r.IgdbId)
                .IsUnique();

            builder.Entity<Genre>()
                .HasIndex(g => g.IgdbId)
                .IsUnique();

            builder.Entity<Platform>()
                .HasIndex(p => p.IgdbId)
                .IsUnique();
        }
    }
}
