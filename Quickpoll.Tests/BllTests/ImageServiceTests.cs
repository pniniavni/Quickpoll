using BLL.Services;

namespace Quickpoll.Tests.BllTests;

public class ImageServiceTests : IDisposable
{
    private readonly string _folder;
    private readonly ImageService _service;

    public ImageServiceTests()
    {
        // A temporary folder, new for every test
        _folder = Path.Combine(Path.GetTempPath(), "quickpoll-test-" + Guid.NewGuid());
        _service = new ImageService(_folder);
    }

    // Runs after each test: removes the temporary folder
    public void Dispose()
    {
        if (Directory.Exists(_folder))
            Directory.Delete(_folder, true);
    }

    [Fact]
    public async Task SaveAsync_InvalidExtension_ThrowsArgumentException()
    {
        using var stream = new MemoryStream(new byte[] { 1, 2, 3 });

        await Assert.ThrowsAsync<ArgumentException>(() => _service.SaveAsync(stream, "virus.exe"));
    }

    [Fact]
    public async Task SaveAsync_TooLargeFile_ThrowsArgumentException()
    {
        using var stream = new MemoryStream(new byte[5 * 1024 * 1024 + 1]);

        await Assert.ThrowsAsync<ArgumentException>(() => _service.SaveAsync(stream, "big.png"));
    }

    [Fact]
    public async Task SaveAsync_ValidFile_SavesFileAndReturnsName()
    {
        using var stream = new MemoryStream(new byte[] { 1, 2, 3 });

        var fileName = await _service.SaveAsync(stream, "photo.png");

        Assert.EndsWith(".png", fileName);
        Assert.True(File.Exists(Path.Combine(_folder, fileName)));
    }
}