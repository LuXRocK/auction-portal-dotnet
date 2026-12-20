using Auctions.Api.Data;
using Microsoft.Extensions.Options;
using Auctions.Api.Configuration;
using Auctions.Shared.Auctions;
using Auctions.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace Auctions.Api.Services;

public class AuctionImageService(
    AppDbContext db,
    IFileStorage fileStorage,
    TimeProvider timeProvider,
    IOptions<AuctionSettings> settings,
    ILogger<AuctionImageService> logger)
{
    public async Task<Result<AuctionImageDto>> AddAsync(string userId, int auctionId, Stream content, CancellationToken cancellationToken)
    {
        var rules = settings.Value;

        if (content.Length > rules.MaxImageSizeBytes) return Result<AuctionImageDto>.Invalid($"Image can be at most {rules.MaxImageSizeBytes / 1024 / 1024} MB.");

        var header = new byte[ImageTypeDetector.HeaderLength];
        await content.ReadAtLeastAsync(header, header.Length, throwOnEndOfStream: false, cancellationToken);
        content.Position = 0;
        var extension = ImageTypeDetector.DetectExtension(header);
        if (extension is null) return Result<AuctionImageDto>.Invalid("Only JPG, PNG and WebP images are allowed.");

        var auction = await db.Auctions
            .Include(a => a.Bids)
            .Include(a => a.Images)
            .FirstOrDefaultAsync(a => a.Id == auctionId, cancellationToken);

        if (auction is null) return Result<AuctionImageDto>.NotFound($"Could not find the auction with id: {auctionId}");

        var fileName = $"{Guid.NewGuid()}{extension}";
        var result = auction.AddImage(userId, fileName, rules.MaxImages, timeProvider.GetUtcNow());

        if (!result.IsSuccess) return Result<AuctionImageDto>.Failure(result.Error.Value, result.Message);

        var path = GetPath(auctionId, fileName);
        try
        {
            await fileStorage.SaveAsync(path, content, cancellationToken);
            await db.SaveChangesAsync(cancellationToken);
        }
        catch
        {
            await fileStorage.DeleteAsync(path, CancellationToken.None);
            throw;
        }
        var image = result.Value!;
        return Result<AuctionImageDto>.Success(new AuctionImageDto(image.Id, $"/uploads/{path}", image.Order));
    }

    public async Task<Result<AuctionImageDto>> RemoveAsync(string userId, int auctionId, int imageId, CancellationToken cancellationToken)
    {
        var auction = await db.Auctions
            .Include(a => a.Bids)
            .Include(a => a.Images)
            .FirstOrDefaultAsync(a => a.Id == auctionId, cancellationToken);
        if (auction is null) return Result<AuctionImageDto>.NotFound($"Could not find the auction with id: {auctionId}");

        var result = auction.RemoveImage(userId, imageId, timeProvider.GetUtcNow());
        if (!result.IsSuccess) return Result<AuctionImageDto>.Failure(result.Error.Value, result.Message);
        await db.SaveChangesAsync(cancellationToken);

        var image = result.Value!;
        var path = GetPath(auctionId, image.FileName);

        try
        {
            await fileStorage.DeleteAsync(path, CancellationToken.None);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Could not delete image file {Path}.", path);
        }
        return Result<AuctionImageDto>.Success(new AuctionImageDto(image.Id, $"/uploads/{path}", image.Order));
    }

    private static string GetPath(int auctionId, string fileName) => $"auctions/{auctionId}/{fileName}";
}
