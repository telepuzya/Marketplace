namespace Marketplace.Api.Storage;

public interface IFileStorage
{
    Task<string> SaveAsync(Stream content, string extension, CancellationToken cancellationToken);

    Task<Stream?> OpenReadAsync(string fileName, CancellationToken cancellationToken);
}
