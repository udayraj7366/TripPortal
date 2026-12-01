using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TripPortal.Models;

namespace TripPortal.Data;

/// <summary>
/// Seeds ASP.NET Core Identity roles, default users, geographic hierarchy, categories,
/// Indian/Bihar/International destinations, attractions, hotels, reviews, and sample inquiries.
/// </summary>
public static partial class DbSeeder
{
    public const string AdminRole = "Admin";
    public const string UserRole = "Registered User";

    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();

        // Ensure database exists / migrations are applied when running locally
        await context.Database.MigrateAsync();

        // 1. Seed Roles
        foreach (var roleName in new[] { AdminRole, UserRole })
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }

        // 2. Seed Default Admin & Demo Traveler Users
        var adminEmail = config["AdminSeed:Email"] ?? "admin@tripportal.local";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        if (adminUser == null)
        {
            adminUser = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true,
                FullName = config["AdminSeed:FullName"] ?? "TripPortal Administrator",
                Bio = "Portal curator managing verified destination guides across India, Bihar, and the world.",
                Country = "India",
                City = "Patna",
                PreferredTheme = "light"
            };
            var result = await userManager.CreateAsync(adminUser, "Admin@12345");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, AdminRole);
            }
        }

        var demoEmail = "traveler@tripportal.local";
        var demoUser = await userManager.FindByEmailAsync(demoEmail);
        if (demoUser == null)
        {
            demoUser = new ApplicationUser
            {
                UserName = demoEmail,
                Email = demoEmail,
                EmailConfirmed = true,
                FullName = "Aarav Sharma",
                Bio = "Heritage explorer passionate about Buddhist circuits in Bihar, Himalayan trails, and global architecture.",
                Country = "India",
                City = "New Delhi",
                PreferredTheme = "light"
            };
            var result = await userManager.CreateAsync(demoUser, "Traveler@12345");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(demoUser, UserRole);
            }
        }

        // Skip content seeding if destinations already exist
        if (await context.TouristPlaces.AnyAsync())
        {
            return;
        }

        // 3. Seed Continents
        var continents = GetContinents();
        await context.Continents.AddRangeAsync(continents);
        await context.SaveChangesAsync();

        var contMap = continents.ToDictionary(c => c.Code, c => c.Id);

        // 4. Seed Countries
        var countries = GetCountries(contMap);
        await context.Countries.AddRangeAsync(countries);
        await context.SaveChangesAsync();

        var countryMap = countries.ToDictionary(c => c.IsoCode, c => c.Id);

        // 5. Seed States (Bihar belongs to India - IND)
        var states = GetStates(countryMap);
        await context.States.AddRangeAsync(states);
        await context.SaveChangesAsync();

        var stateMap = states.ToDictionary(s => $"{s.CountryId}:{s.Name}", s => s.Id);

        // 6. Seed Cities
        var cities = GetCities(countryMap, stateMap);
        await context.Cities.AddRangeAsync(cities);
        await context.SaveChangesAsync();

        var cityMap = cities.ToDictionary(c => $"{c.StateId}:{c.Name}", c => c.Id);

        // 7. Seed Categories
        var categories = GetCategories();
        await context.Categories.AddRangeAsync(categories);
        await context.SaveChangesAsync();

        var catMap = categories.ToDictionary(c => c.Slug, c => c.Id);

        // 8. Seed TouristPlaces (India, Bihar Special, International)
        var places = new List<TouristPlace>();
        places.AddRange(BuildIndiaDestinations(countryMap, stateMap, cityMap, catMap));
        places.AddRange(BuildBiharDestinations(countryMap, stateMap, cityMap, catMap));
        places.AddRange(BuildInternationalDestinations(countryMap, stateMap, cityMap, catMap));

        await context.TouristPlaces.AddRangeAsync(places);
        await context.SaveChangesAsync();

        var placeMap = places.ToDictionary(p => p.Slug, p => p);

        // 9. Seed DestinationImages (multiple gallery images per destination)
        var images = new List<DestinationImage>();
        foreach (var p in places)
        {
            images.Add(new DestinationImage
            {
                TouristPlaceId = p.Id,
                ImageUrl = p.MainImageUrl ?? "/images/destinations/world-city.svg",
                Caption = $"{p.Name} — Main Panorama",
                AltText = $"{p.Name} scenic view",
                IsPrimary = true,
                DisplayOrder = 1
            });
            images.Add(new DestinationImage
            {
                TouristPlaceId = p.Id,
                ImageUrl = GetSecondaryImage(p),
                Caption = $"{p.Name} — Heritage & Surroundings",
                AltText = $"{p.Name} surroundings",
                IsPrimary = false,
                DisplayOrder = 2
            });
        }
        await context.DestinationImages.AddRangeAsync(images);

        // 10. Seed Attractions, Hotels, Reviews, ContactMessages, NewsletterSubscribers
        var attractions = BuildAttractions(placeMap);
        await context.Attractions.AddRangeAsync(attractions);

        var hotels = BuildHotels(placeMap);
        await context.Hotels.AddRangeAsync(hotels);

        var reviews = BuildReviews(placeMap, demoUser.Id, adminUser.Id);
        await context.Reviews.AddRangeAsync(reviews);

        await context.SaveChangesAsync();

        // Sync AverageRating and ReviewCount on reviewed destinations
        foreach (var group in reviews.GroupBy(r => r.TouristPlaceId))
        {
            var place = places.First(p => p.Id == group.Key);
            place.ReviewCount = group.Count();
            place.AverageRating = Math.Round((decimal)group.Average(r => r.Rating), 2);
        }

        await context.ContactMessages.AddRangeAsync(
            new ContactMessage
            {
                FullName = "Priya Verma",
                Email = "priya.verma@example.com",
                Subject = "Bihar Buddhist Circuit Itinerary Query",
                Message = "Looking for rail connectivity guidance between Bodh Gaya, Rajgir, and Nalanda for a 4-day heritage trip.",
                IsRead = false,
                CreatedAt = DateTime.UtcNow.AddDays(-2)
            },
            new ContactMessage
            {
                FullName = "Rohan Kulkarni",
                Email = "rohan.k@example.com",
                Subject = "Switzerland & Paris Season Advice",
                Message = "Appreciate the clear currency and best-season breakdown on the International Tourism page.",
                IsRead = true,
                AdminNotes = "Reviewed and acknowledged.",
                CreatedAt = DateTime.UtcNow.AddDays(-5)
            });

        await context.NewsletterSubscribers.AddRangeAsync(
            new NewsletterSubscriber { Email = "traveler@tripportal.local", Name = "Aarav Sharma", IsActive = true },
            new NewsletterSubscriber { Email = "heritage.explorer@example.com", Name = "Meera Nair", IsActive = true });

        await context.SaveChangesAsync();
    }

    private static string GetSecondaryImage(TouristPlace p)
    {
        if (p.IsBiharSpecial)
        {
            return p.BiharSection switch
            {
                "Religious" => "/images/destinations/bihar-mahabodhi.svg",
                "Nature" => "/images/destinations/bihar-waterfall.svg",
                "Historical" => "/images/destinations/bihar-nalanda.svg",
                _ => "/images/destinations/bihar-museum.svg"
            };
        }
        return "/images/destinations/world-coastal.svg";
    }
}
