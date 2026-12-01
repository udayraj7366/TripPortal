using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TripPortal.Models;

namespace TripPortal.Data;

/// <summary>
/// Primary Entity Framework Core DbContext targeting Microsoft SQL Server (TripPortalDB).
/// </summary>
public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Continent> Continents => Set<Continent>();
    public DbSet<Country> Countries => Set<Country>();
    public DbSet<State> States => Set<State>();
    public DbSet<City> Cities => Set<City>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<TouristPlace> TouristPlaces => Set<TouristPlace>();
    public DbSet<DestinationImage> DestinationImages => Set<DestinationImage>();
    public DbSet<Attraction> Attractions => Set<Attraction>();
    public DbSet<Hotel> Hotels => Set<Hotel>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<Favorite> Favorites => Set<Favorite>();
    public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();
    public DbSet<NewsletterSubscriber> NewsletterSubscribers => Set<NewsletterSubscriber>();
    public DbSet<RecentlyViewed> RecentlyViewed => Set<RecentlyViewed>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Rename ASP.NET Identity user table cleanly to Users (with Identity prefix removed where helpful)
        builder.Entity<ApplicationUser>(entity =>
        {
            entity.ToTable("Users");
            entity.HasIndex(u => u.Email).IsUnique();
        });

        builder.Entity<Continent>(entity =>
        {
            entity.ToTable("Continents");
            entity.HasIndex(c => c.Name).IsUnique();
            entity.HasIndex(c => c.Code).IsUnique();
        });

        builder.Entity<Country>(entity =>
        {
            entity.ToTable("Countries");
            entity.HasIndex(c => c.Name).IsUnique();
            entity.HasIndex(c => c.IsoCode).IsUnique();
            entity.HasIndex(c => c.ContinentId);

            entity.HasOne(c => c.Continent)
                .WithMany(ct => ct.Countries)
                .HasForeignKey(c => c.ContinentId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<State>(entity =>
        {
            entity.ToTable("States");
            entity.HasIndex(s => new { s.CountryId, s.Name }).IsUnique();

            entity.HasOne(s => s.Country)
                .WithMany(c => c.States)
                .HasForeignKey(s => s.CountryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<City>(entity =>
        {
            entity.ToTable("Cities");
            entity.HasIndex(c => new { c.StateId, c.Name }).IsUnique();

            entity.HasOne(c => c.State)
                .WithMany(s => s.Cities)
                .HasForeignKey(c => c.StateId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Category>(entity =>
        {
            entity.ToTable("Categories");
            entity.HasIndex(c => c.Name).IsUnique();
            entity.HasIndex(c => c.Slug).IsUnique();
        });

        builder.Entity<TouristPlace>(entity =>
        {
            entity.ToTable("TouristPlaces", t =>
            {
                t.HasCheckConstraint("CK_TouristPlaces_BudgetRange",
                    "([EstimatedBudgetMin] IS NULL OR [EstimatedBudgetMin] >= 0) AND ([EstimatedBudgetMax] IS NULL OR [EstimatedBudgetMax] >= 0)");
                t.HasCheckConstraint("CK_TouristPlaces_AverageRating",
                    "[AverageRating] >= 0 AND [AverageRating] <= 5");
            });

            entity.HasIndex(p => p.Slug).IsUnique();
            entity.HasIndex(p => p.Name);
            entity.HasIndex(p => new { p.CountryId, p.StateId, p.CategoryId });
            entity.HasIndex(p => new { p.IsBiharSpecial, p.IsFeatured, p.IsTrending });

            entity.HasOne(p => p.Country)
                .WithMany(c => c.TouristPlaces)
                .HasForeignKey(p => p.CountryId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(p => p.State)
                .WithMany(s => s.TouristPlaces)
                .HasForeignKey(p => p.StateId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(p => p.City)
                .WithMany(c => c.TouristPlaces)
                .HasForeignKey(p => p.CityId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(p => p.Category)
                .WithMany(c => c.TouristPlaces)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<DestinationImage>(entity =>
        {
            entity.ToTable("DestinationImages");
            entity.HasIndex(i => i.TouristPlaceId);

            entity.HasOne(i => i.TouristPlace)
                .WithMany(p => p.Images)
                .HasForeignKey(i => i.TouristPlaceId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Attraction>(entity =>
        {
            entity.ToTable("Attractions");
            entity.HasIndex(a => a.TouristPlaceId);

            entity.HasOne(a => a.TouristPlace)
                .WithMany(p => p.Attractions)
                .HasForeignKey(a => a.TouristPlaceId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Hotel>(entity =>
        {
            entity.ToTable("Hotels", t =>
            {
                t.HasCheckConstraint("CK_Hotels_StarRating", "[StarRating] BETWEEN 1 AND 5");
            });
            entity.HasIndex(h => h.TouristPlaceId);

            entity.HasOne(h => h.TouristPlace)
                .WithMany(p => p.Hotels)
                .HasForeignKey(h => h.TouristPlaceId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Review>(entity =>
        {
            entity.ToTable("Reviews", t =>
            {
                t.HasCheckConstraint("CK_Reviews_Rating", "[Rating] BETWEEN 1 AND 5");
            });
            entity.HasIndex(r => new { r.TouristPlaceId, r.IsApproved });
            entity.HasIndex(r => r.UserId);

            entity.HasOne(r => r.TouristPlace)
                .WithMany(p => p.Reviews)
                .HasForeignKey(r => r.TouristPlaceId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(r => r.User)
                .WithMany(u => u.Reviews)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Favorite>(entity =>
        {
            entity.ToTable("Favorites");
            entity.HasIndex(f => new { f.UserId, f.TouristPlaceId }).IsUnique();

            entity.HasOne(f => f.TouristPlace)
                .WithMany(p => p.Favorites)
                .HasForeignKey(f => f.TouristPlaceId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(f => f.User)
                .WithMany(u => u.Favorites)
                .HasForeignKey(f => f.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<ContactMessage>(entity =>
        {
            entity.ToTable("ContactMessages");
            entity.HasIndex(m => new { m.IsRead, m.CreatedAt });
        });

        builder.Entity<NewsletterSubscriber>(entity =>
        {
            entity.ToTable("NewsletterSubscribers");
            entity.HasIndex(n => n.Email).IsUnique();
        });

        builder.Entity<RecentlyViewed>(entity =>
        {
            entity.ToTable("RecentlyViewed");
            entity.HasIndex(rv => new { rv.UserId, rv.ViewedAt });
            entity.HasIndex(rv => new { rv.SessionKey, rv.ViewedAt });

            entity.HasOne(rv => rv.TouristPlace)
                .WithMany(p => p.RecentlyViewedEntries)
                .HasForeignKey(rv => rv.TouristPlaceId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(rv => rv.User)
                .WithMany(u => u.RecentlyViewedPlaces)
                .HasForeignKey(rv => rv.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
