namespace Auctions.Api.Services;

public interface IFileStorage
{
    Task SaveAsync(string path, Stream content, CancellationToken cancellationToken);
    Task DeleteAsync(string path, CancellationToken cancellationToken);
}