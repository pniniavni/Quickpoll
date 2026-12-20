namespace BLL.Services;

public interface IImageService
{
    // Saves the image and returns the new file name.
    // Throws ArgumentException for a bad file type or size.
    Task<string> SaveAsync(Stream content, string originalFileName);
    void Delete(string fileName);
}
