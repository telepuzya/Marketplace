namespace Marketplace.Api.Storage;

public sealed class LocalFileStorage : IFileStorage
{
    private readonly string _root;

    public LocalFileStorage(IConfiguration configuration, IWebHostEnvironment environment)
    {
        var configured = configuration["Storage:UploadPath"] ?? "uploads";
        _root = Path.IsPathRooted(configured)
            ? configured
            : Path.Combine(environment.ContentRootPath, configured);
        Directory.CreateDirectory(_root);
    }

    public async Task<string> SaveAsync(Stream content, string extension, CancellationToken cancellationToken)
    {
        var fileName = $"{Guid.NewGuid():N}{extension}";
        await using var target = File.Create(Path.Combine(_root, fileName));
        await content.CopyToAsync(target, cancellationToken);
        return fileName;
    }

    public Task<Stream?> OpenReadAsync(string fileName, CancellationToken cancellationToken)
    {
        var path = Path.Combine(_root, Path.GetFileName(fileName));
        Stream? stream = File.Exists(path) ? File.OpenRead(path) : null;
        return Task.FromResult(stream);
    }
}
