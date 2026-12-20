using Auctions.Api.Configuration;
using Microsoft.Extensions.Options;

namespace Auctions.Api.Services;

public class LocalFileStorage(IOptions<FileStorageSettings> options, IHostEnvironment environment) : IFileStorage
{
    private readonly string rootPath = Path.Combine(environment.ContentRootPath, options.Value.RootPath);

    public async Task SaveAsync(string path, Stream content, CancellationToken cancellationToken)
    {
        var fullPath = Path.Combine(rootPath, path);
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);

        await using var file = File.Create(fullPath);
        await content.CopyToAsync(file, cancellationToken);
    }

    public Task DeleteAsync(string path, CancellationToken cancellationToken)
    {
        var fullPath = Path.Combine(rootPath, path);
        File.Delete(fullPath);
        return Task.CompletedTask;
    }
}
