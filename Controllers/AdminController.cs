using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TripPortal.Data;
using TripPortal.Models;
using TripPortal.Services;
using TripPortal.ViewModels;

namespace TripPortal.Controllers;

[Authorize(Roles = DbSeeder.AdminRole)]
public class AdminController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IFileUploadService _fileUpload;
    private readonly ITouristService _touristService;

    public AdminController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        IFileUploadService fileUpload,
        ITouristService touristService)
    {
        _context = context;
        _userManager = userManager;
        _fileUpload = fileUpload;
        _touristService = touristService;
    }

    public async Task<IActionResult> Dashboard()
    {
        var vm = new AdminDashboardViewModel
        {
            TotalUsers = await _context.Users.CountAsync(),
            TotalContinents = await _context.Continents.CountAsync(),
            TotalCountries = await _context.Countries.CountAsync(),
            TotalStates = await _context.States.CountAsync(),
            TotalCities = await _context.Cities.CountAsync(),
            TotalCategories = await _context.Categories.CountAsync(),
            TotalDestinations = await _context.TouristPlaces.CountAsync(),
            TotalBiharDestinations = await _context.TouristPlaces.CountAsync(p => p.IsBiharSpecial),
            TotalReviews = await _context.Reviews.CountAsync(),
            TotalHotels = await _context.Hotels.CountAsync(),
            UnreadMessages = await _context.ContactMessages.CountAsync(m => !m.IsRead),
            ActiveSubscribers = await _context.NewsletterSubscribers.CountAsync(s => s.IsActive),
            RecentDestinations = await _context.TouristPlaces
                .AsNoTracking()
                .Include(p => p.Country)
                .Include(p => p.State)
                .Include(p => p.Category)
                .OrderByDescending(p => p.CreatedAt)
                .Take(6)
                .ToListAsync(),
            RecentReviews = await _context.Reviews
                .AsNoTracking()
                .Include(r => r.User)
                .Include(r => r.TouristPlace)
                .OrderByDescending(r => r.CreatedAt)
                .Take(5)
                .ToListAsync(),
            RecentMessages = await _context.ContactMessages
                .AsNoTracking()
                .OrderByDescending(m => m.CreatedAt)
                .Take(5)
                .ToListAsync()
        };

        return View(vm);
    }

    // ==================== DESTINATIONS CRUD ====================
    public async Task<IActionResult> Destinations(string? q)
    {
        var query = _context.TouristPlaces
            .AsNoTracking()
            .Include(p => p.Country)
            .Include(p => p.State)
            .Include(p => p.Category)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim();
            query = query.Where(p => p.Name.Contains(term) || p.Country!.Name.Contains(term));
        }

        ViewBag.Search = q;
        var list = await query.OrderByDescending(p => p.Id).ToListAsync();
        return View(list);
    }

    [HttpGet]
    public async Task<IActionResult> CreateDestination()
    {
        var vm = new DestinationFormViewModel();
        await PopulateDropdownsAsync(vm);
        return View("DestinationForm", vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateDestination(DestinationFormViewModel vm)
    {
        if (await _context.TouristPlaces.AnyAsync(p => p.Slug == vm.Slug))
        {
            ModelState.AddModelError(nameof(vm.Slug), "This slug is already in use. Please choose a unique slug.");
        }

        if (!ModelState.IsValid)
        {
            await PopulateDropdownsAsync(vm);
            return View("DestinationForm", vm);
        }

        var imagePath = vm.MainImageUrl;
        if (vm.ImageUpload != null && vm.ImageUpload.Length > 0)
        {
            var upload = await _fileUpload.SaveDestinationImageAsync(vm.ImageUpload);
            if (!upload.Success)
            {
                ModelState.AddModelError(nameof(vm.ImageUpload), upload.Error ?? "Upload failed.");
                await PopulateDropdownsAsync(vm);
                return View("DestinationForm", vm);
            }
            imagePath = upload.RelativePath;
        }

        var place = new TouristPlace
        {
            Name = vm.Name.Trim(),
            Slug = vm.Slug.Trim().ToLowerInvariant(),
            Tagline = vm.Tagline?.Trim(),
            ShortDescription = vm.ShortDescription.Trim(),
            FullDescription = vm.FullDescription.Trim(),
            HistoryAndCulture = vm.HistoryAndCulture?.Trim(),
            FamousAttractions = vm.FamousAttractions?.Trim(),
            BestTimeToVisit = vm.BestTimeToVisit?.Trim(),
            OpeningHours = vm.OpeningHours?.Trim(),
            EntryFee = vm.EntryFee?.Trim(),
            AverageWeather = vm.AverageWeather?.Trim(),
            CurrencyInfo = vm.CurrencyInfo?.Trim(),
            LocalFood = vm.LocalFood?.Trim(),
            LocalTransportation = vm.LocalTransportation?.Trim(),
            TravelTips = vm.TravelTips?.Trim(),
            SafetyInformation = vm.SafetyInformation?.Trim(),
            EstimatedBudgetMin = vm.EstimatedBudgetMin,
            EstimatedBudgetMax = vm.EstimatedBudgetMax,
            BudgetTier = vm.BudgetTier,
            CurrencyCode = vm.CurrencyCode,
            Latitude = vm.Latitude,
            Longitude = vm.Longitude,
            MainImageUrl = string.IsNullOrWhiteSpace(imagePath) ? "/images/destinations/world-city.svg" : imagePath,
            IsFeatured = vm.IsFeatured,
            IsTrending = vm.IsTrending,
            IsPopular = vm.IsPopular,
            IsBiharSpecial = vm.IsBiharSpecial,
            BiharSection = vm.BiharSection,
            PopularityScore = vm.PopularityScore,
            CountryId = vm.CountryId,
            StateId = vm.StateId,
            CityId = vm.CityId,
            CategoryId = vm.CategoryId,
            CreatedAt = DateTime.UtcNow
        };

        _context.TouristPlaces.Add(place);
        await _context.SaveChangesAsync();

        _context.DestinationImages.Add(new DestinationImage
        {
            TouristPlaceId = place.Id,
            ImageUrl = place.MainImageUrl!,
            Caption = place.Name,
            AltText = place.Name,
            IsPrimary = true,
            DisplayOrder = 1
        });
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Destination '{place.Name}' created successfully.";
        return RedirectToAction(nameof(Destinations));
    }

    [HttpGet]
    public async Task<IActionResult> EditDestination(int id)
    {
        var place = await _context.TouristPlaces.FindAsync(id);
        if (place == null) return NotFound();

        var vm = new DestinationFormViewModel
        {
            Id = place.Id,
            Name = place.Name,
            Slug = place.Slug,
            Tagline = place.Tagline,
            ShortDescription = place.ShortDescription,
            FullDescription = place.FullDescription,
            HistoryAndCulture = place.HistoryAndCulture,
            FamousAttractions = place.FamousAttractions,
            BestTimeToVisit = place.BestTimeToVisit,
            OpeningHours = place.OpeningHours,
            EntryFee = place.EntryFee,
            AverageWeather = place.AverageWeather,
            CurrencyInfo = place.CurrencyInfo,
            LocalFood = place.LocalFood,
            LocalTransportation = place.LocalTransportation,
            TravelTips = place.TravelTips,
            SafetyInformation = place.SafetyInformation,
            EstimatedBudgetMin = place.EstimatedBudgetMin,
            EstimatedBudgetMax = place.EstimatedBudgetMax,
            BudgetTier = place.BudgetTier,
            CurrencyCode = place.CurrencyCode,
            Latitude = place.Latitude,
            Longitude = place.Longitude,
            MainImageUrl = place.MainImageUrl,
            IsFeatured = place.IsFeatured,
            IsTrending = place.IsTrending,
            IsPopular = place.IsPopular,
            IsBiharSpecial = place.IsBiharSpecial,
            BiharSection = place.BiharSection,
            PopularityScore = place.PopularityScore,
            CountryId = place.CountryId,
            StateId = place.StateId,
            CityId = place.CityId,
            CategoryId = place.CategoryId
        };

        await PopulateDropdownsAsync(vm);
        return View("DestinationForm", vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditDestination(DestinationFormViewModel vm)
    {
        var place = await _context.TouristPlaces.FindAsync(vm.Id);
        if (place == null) return NotFound();

        if (await _context.TouristPlaces.AnyAsync(p => p.Slug == vm.Slug && p.Id != vm.Id))
        {
            ModelState.AddModelError(nameof(vm.Slug), "Another destination already uses this slug.");
        }

        if (!ModelState.IsValid)
        {
            await PopulateDropdownsAsync(vm);
            return View("DestinationForm", vm);
        }

        if (vm.ImageUpload != null && vm.ImageUpload.Length > 0)
        {
            var upload = await _fileUpload.SaveDestinationImageAsync(vm.ImageUpload);
            if (!upload.Success)
            {
                ModelState.AddModelError(nameof(vm.ImageUpload), upload.Error ?? "Upload failed.");
                await PopulateDropdownsAsync(vm);
                return View("DestinationForm", vm);
            }
            place.MainImageUrl = upload.RelativePath;
            _context.DestinationImages.Add(new DestinationImage
            {
                TouristPlaceId = place.Id,
                ImageUrl = upload.RelativePath!,
                Caption = $"{vm.Name} — Uploaded photo",
                IsPrimary = false,
                DisplayOrder = 10
            });
        }
        else if (!string.IsNullOrWhiteSpace(vm.MainImageUrl))
        {
            place.MainImageUrl = vm.MainImageUrl.Trim();
        }

        place.Name = vm.Name.Trim();
        place.Slug = vm.Slug.Trim().ToLowerInvariant();
        place.Tagline = vm.Tagline?.Trim();
        place.ShortDescription = vm.ShortDescription.Trim();
        place.FullDescription = vm.FullDescription.Trim();
        place.HistoryAndCulture = vm.HistoryAndCulture?.Trim();
        place.FamousAttractions = vm.FamousAttractions?.Trim();
        place.BestTimeToVisit = vm.BestTimeToVisit?.Trim();
        place.OpeningHours = vm.OpeningHours?.Trim();
        place.EntryFee = vm.EntryFee?.Trim();
        place.AverageWeather = vm.AverageWeather?.Trim();
        place.CurrencyInfo = vm.CurrencyInfo?.Trim();
        place.LocalFood = vm.LocalFood?.Trim();
        place.LocalTransportation = vm.LocalTransportation?.Trim();
        place.TravelTips = vm.TravelTips?.Trim();
        place.SafetyInformation = vm.SafetyInformation?.Trim();
        place.EstimatedBudgetMin = vm.EstimatedBudgetMin;
        place.EstimatedBudgetMax = vm.EstimatedBudgetMax;
        place.BudgetTier = vm.BudgetTier;
        place.CurrencyCode = vm.CurrencyCode;
        place.Latitude = vm.Latitude;
        place.Longitude = vm.Longitude;
        place.IsFeatured = vm.IsFeatured;
        place.IsTrending = vm.IsTrending;
        place.IsPopular = vm.IsPopular;
        place.IsBiharSpecial = vm.IsBiharSpecial;
        place.BiharSection = vm.BiharSection;
        place.PopularityScore = vm.PopularityScore;
        place.CountryId = vm.CountryId;
        place.StateId = vm.StateId;
        place.CityId = vm.CityId;
        place.CategoryId = vm.CategoryId;
        place.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = $"Destination '{place.Name}' updated successfully.";
        return RedirectToAction(nameof(Destinations));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteDestination(int id)
    {
        var place = await _context.TouristPlaces.FindAsync(id);
        if (place != null)
        {
            _context.TouristPlaces.Remove(place);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Destination '{place.Name}' deleted.";
        }
        return RedirectToAction(nameof(Destinations));
    }

    // ==================== GEOGRAPHY & CATEGORIES ====================
    public async Task<IActionResult> Geography()
    {
        ViewBag.Continents = await _context.Continents.OrderBy(c => c.DisplayOrder).ToListAsync();
        ViewBag.Countries = await _context.Countries.Include(c => c.Continent).OrderBy(c => c.Name).ToListAsync();
        ViewBag.States = await _context.States.Include(s => s.Country).OrderBy(s => s.Country!.Name).ThenBy(s => s.Name).ToListAsync();
        ViewBag.Cities = await _context.Cities.Include(c => c.State)!.ThenInclude(s => s!.Country).OrderBy(c => c.Name).ToListAsync();
        ViewBag.Categories = await _context.Categories.OrderBy(c => c.DisplayOrder).ToListAsync();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddContinent(Continent model)
    {
        if (ModelState.IsValid)
        {
            _context.Continents.Add(model);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Continent '{model.Name}' added.";
        }
        return RedirectToAction(nameof(Geography));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddCountry(Country model)
    {
        if (ModelState.IsValid)
        {
            _context.Countries.Add(model);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Country '{model.Name}' added.";
        }
        return RedirectToAction(nameof(Geography));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddState(State model)
    {
        if (ModelState.IsValid)
        {
            _context.States.Add(model);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"State '{model.Name}' added.";
        }
        return RedirectToAction(nameof(Geography));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddCity(City model)
    {
        if (ModelState.IsValid)
        {
            _context.Cities.Add(model);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"City/District '{model.Name}' added.";
        }
        return RedirectToAction(nameof(Geography));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddCategory(Category model)
    {
        if (ModelState.IsValid)
        {
            _context.Categories.Add(model);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Category '{model.Name}' added.";
        }
        return RedirectToAction(nameof(Geography));
    }

    // ==================== ATTRACTIONS & HOTELS ====================
    public async Task<IActionResult> HotelsAndAttractions()
    {
        ViewBag.Places = await _context.TouristPlaces.AsNoTracking().OrderBy(p => p.Name).ToListAsync();
        ViewBag.Attractions = await _context.Attractions.Include(a => a.TouristPlace).OrderByDescending(a => a.Id).ToListAsync();
        ViewBag.Hotels = await _context.Hotels.Include(h => h.TouristPlace).OrderByDescending(h => h.Id).ToListAsync();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddAttraction(Attraction model)
    {
        if (ModelState.IsValid)
        {
            _context.Attractions.Add(model);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Attraction '{model.Name}' added.";
        }
        return RedirectToAction(nameof(HotelsAndAttractions));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteAttraction(int id)
    {
        var item = await _context.Attractions.FindAsync(id);
        if (item != null)
        {
            _context.Attractions.Remove(item);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(HotelsAndAttractions));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddHotel(Hotel model)
    {
        if (ModelState.IsValid)
        {
            if (string.IsNullOrWhiteSpace(model.ImageUrl)) model.ImageUrl = "/images/destinations/hotel-stay.svg";
            _context.Hotels.Add(model);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Hotel '{model.Name}' added.";
        }
        return RedirectToAction(nameof(HotelsAndAttractions));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteHotel(int id)
    {
        var item = await _context.Hotels.FindAsync(id);
        if (item != null)
        {
            _context.Hotels.Remove(item);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(HotelsAndAttractions));
    }

    // ==================== REVIEWS, USERS, MESSAGES, SUBSCRIBERS ====================
    public async Task<IActionResult> Reviews()
    {
        var list = await _context.Reviews
            .AsNoTracking()
            .Include(r => r.User)
            .Include(r => r.TouristPlace)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
        return View(list);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleReviewApproval(int id)
    {
        var review = await _context.Reviews.FindAsync(id);
        if (review != null)
        {
            review.IsApproved = !review.IsApproved;
            await _context.SaveChangesAsync();
            await _touristService.RecalculateRatingAsync(review.TouristPlaceId);
        }
        return RedirectToAction(nameof(Reviews));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteReview(int id)
    {
        var review = await _context.Reviews.FindAsync(id);
        if (review != null)
        {
            var placeId = review.TouristPlaceId;
            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();
            await _touristService.RecalculateRatingAsync(placeId);
        }
        return RedirectToAction(nameof(Reviews));
    }

    public async Task<IActionResult> Users()
    {
        var users = await _userManager.Users.OrderByDescending(u => u.CreatedAt).ToListAsync();
        var rolesMap = new Dictionary<string, IList<string>>();
        foreach (var u in users)
        {
            rolesMap[u.Id] = await _userManager.GetRolesAsync(u);
        }
        ViewBag.RolesMap = rolesMap;
        return View(users);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleAdminRole(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return NotFound();

        if (await _userManager.IsInRoleAsync(user, DbSeeder.AdminRole))
        {
            // Prevent removing Admin role from the current signed-in admin
            if (user.UserName != User.Identity?.Name)
            {
                await _userManager.RemoveFromRoleAsync(user, DbSeeder.AdminRole);
                await _userManager.AddToRoleAsync(user, DbSeeder.UserRole);
            }
        }
        else
        {
            await _userManager.AddToRoleAsync(user, DbSeeder.AdminRole);
        }
        return RedirectToAction(nameof(Users));
    }

    public async Task<IActionResult> MessagesAndSubscribers()
    {
        ViewBag.Messages = await _context.ContactMessages.OrderByDescending(m => m.CreatedAt).ToListAsync();
        ViewBag.Subscribers = await _context.NewsletterSubscribers.OrderByDescending(s => s.SubscribedAt).ToListAsync();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkMessageRead(int id)
    {
        var msg = await _context.ContactMessages.FindAsync(id);
        if (msg != null)
        {
            msg.IsRead = !msg.IsRead;
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(MessagesAndSubscribers));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteMessage(int id)
    {
        var msg = await _context.ContactMessages.FindAsync(id);
        if (msg != null)
        {
            _context.ContactMessages.Remove(msg);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(MessagesAndSubscribers));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteSubscriber(int id)
    {
        var sub = await _context.NewsletterSubscribers.FindAsync(id);
        if (sub != null)
        {
            _context.NewsletterSubscribers.Remove(sub);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(MessagesAndSubscribers));
    }

    private async Task PopulateDropdownsAsync(DestinationFormViewModel vm)
    {
        vm.Countries = await _context.Countries.AsNoTracking().OrderBy(c => c.Name).ToListAsync();
        vm.States = await _context.States.AsNoTracking().Include(s => s.Country).OrderBy(s => s.Name).ToListAsync();
        vm.Cities = await _context.Cities.AsNoTracking().Include(c => c.State).OrderBy(c => c.Name).ToListAsync();
        vm.Categories = await _context.Categories.AsNoTracking().OrderBy(c => c.DisplayOrder).ToListAsync();
    }
}
