namespace BLL.Services;

public class ImageService : IImageService
{
    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
    private const long MaxSizeBytes = 5 * 1024 * 1024;
    private readonly string _imagesPath;

    public ImageService(string imagesPath)
    {
        _imagesPath = imagesPath;
    }

    public async Task<string> SaveAsync(Stream content, string originalFileName)
    {
        var extension = Path.GetExtension(originalFileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
            throw new ArgumentException("File type is not allowed");

        if (content.CanSeek && content.Length > MaxSizeBytes)
            throw new ArgumentException("File is too large (max 5MB)");

        Directory.CreateDirectory(_imagesPath);

        var fileName = Guid.NewGuid() + extension;
        var fullPath = Path.Combine(_imagesPath, fileName);

        using var fileStream = new FileStream(fullPath, FileMode.Create);
        await content.CopyToAsync(fileStream);

        return fileName;
    }

    public void Delete(string fileName)
    {
        var safeName = Path.GetFileName(fileName);
        var fullPath = Path.Combine(_imagesPath, safeName);
        if (File.Exists(fullPath))
            File.Delete(fullPath);
    }
}