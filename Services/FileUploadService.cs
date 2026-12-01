namespace TripPortal.Services;

public interface IFileUploadService
{
    Task<(bool Success, string? RelativePath, string? Error)> SaveDestinationImageAsync(IFormFile file);
}

public class FileUploadService : IFileUploadService
{
    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".webp"
    };

    private static readonly HashSet<string> AllowedMimeTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "image/jpeg", "image/png", "image/webp"
    };

    private const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5 MB
    private readonly IWebHostEnvironment _env;

    public FileUploadService(IWebHostEnvironment env)
    {
        _env = env;
    }

    public async Task<(bool Success, string? RelativePath, string? Error)> SaveDestinationImageAsync(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return (false, null, "No file uploaded.");

        if (file.Length > MaxFileSizeBytes)
            return (false, null, "Image file size must not exceed 5 MB.");

        var ext = Path.GetExtension(file.FileName);
        if (string.IsNullOrEmpty(ext) || !AllowedExtensions.Contains(ext))
            return (false, null, "Only .jpg, .jpeg, .png, and .webp images are allowed.");

        if (!AllowedMimeTypes.Contains(file.ContentType))
            return (false, null, "Invalid image content type.");

        var uploadsDir = Path.Combine(_env.WebRootPath, "uploads", "destinations");
        Directory.CreateDirectory(uploadsDir);

        var fileName = $"{Guid.NewGuid():N}{ext.ToLowerInvariant()}";
        var fullPath = Path.Combine(uploadsDir, fileName);

        await using var stream = new FileStream(fullPath, FileMode.Create);
        await file.CopyToAsync(stream);

        return (true, $"/uploads/destinations/{fileName}", null);
    }
}
