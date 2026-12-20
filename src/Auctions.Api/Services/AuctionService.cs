using Auctions.Api.Configuration;
using Auctions.Api.Data;
using Auctions.Api.Domain;
using Auctions.Shared.Auctions;
using Auctions.Shared.Bids;
using Auctions.Shared.Common;
using Auctions.Shared.Notifications;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Auctions.Api.Services;

public class AuctionService(
    AppDbContext db,
    TimeProvider timeProvider,
    IOptions<AuctionSettings> settings,
    IAuctionNotifier notifier)
{
    public async Task<Result<PagedResult<AuctionDto>>> GetAuctionsAsync(
        AuctionQuery query,
        CancellationToken cancellationToken)
    {
        var auctions = db.Auctions
            .Include(a => a.Images)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var search = query.Search.Trim().ToLower();
            auctions = auctions.Where(a => a.Title.ToLower().Contains(search));
        }

        if (!string.IsNullOrWhiteSpace(query.Status))
        {
            var statusName = Enum.GetNames<AuctionStatus>().FirstOrDefault(name => string.Equals(name, query.Status, StringComparison.OrdinalIgnoreCase));

            if(statusName is null) return Result<PagedResult<AuctionDto>>.Invalid($"Unknown status '{query.Status}'.");

            var status = Enum.Parse<AuctionStatus>(statusName);
            auctions = auctions.Where(a => a.Status == status);
        }

        var totalCount = await auctions.CountAsync(cancellationToken);

        var items = await auctions
            .OrderBy(a => a.EndsAt)
            .ThenBy(a => a.Id)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(cancellationToken);

        var page = new PagedResult<AuctionDto>(
            items.Select(a => a.ToDto()).ToList(),
            query.Page,
            query.PageSize,
            totalCount);

        return Result<PagedResult<AuctionDto>>.Success(page);
    }

    public async Task<Result<AuctionDto>> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var auction = await db.Auctions
            .Include(a => a.Images)
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);

        return auction is null
            ? Result<AuctionDto>.NotFound($"Auction {id} not found.")
            : Result<AuctionDto>.Success(auction.ToDto());
    }

    public async Task<Result<AuctionDto>> CreateAsync(
        string sellerId,
        CreateAuctionRequest request,
        CancellationToken cancellationToken)
    {
        var rules = settings.Value;

        var result = Auction.Create(
            sellerId: sellerId,
            title: request.Title,
            description: request.Description,
            startingPrice: request.StartingPrice,
            durationDays: request.DurationDays,
            minDurationDays: rules.MinDurationDays,
            maxDurationDays: rules.MaxDurationDays,
            now: timeProvider.GetUtcNow());

        if (!result.IsSuccess) return Result<AuctionDto>.Failure(result.Error.Value, result.Message!);

        var auction = result.Value!;
        db.Auctions.Add(auction);
        await db.SaveChangesAsync(cancellationToken);

        return Result<AuctionDto>.Success(auction.ToDto());
    }

    public async Task<Result<AuctionDto>> UpdateAsync(
        string userId,
        int id,
        UpdateAuctionRequest request,
        CancellationToken cancellationToken)
    {
        var auction = await db.Auctions
            .Include(a => a.Images)
            .Include(a => a.Bids)
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);

        if (auction is null) return Result<AuctionDto>.NotFound($"Auction {id} not found");

        var result = auction.UpdateDetails(
            userId: userId,
            title: request.Title,
            description: request.Description,
            startingPrice: request.StartingPrice,
            now: timeProvider.GetUtcNow());

        if (!result.IsSuccess) return Result<AuctionDto>.Failure(result.Error.Value, result.Message!);

        await db.SaveChangesAsync(cancellationToken);

        return Result<AuctionDto>.Success(auction.ToDto());
    }

    public async Task<Result<BidDto>> PlaceBidAsync(
        string bidderId,
        int auctionId,
        PlaceBidRequest request,
        CancellationToken cancellationToken)
    {
        var rules = settings.Value;
        for (int attempt = 0; attempt < rules.MaxBidAttempts; attempt++)
        {
            var auction = await db.Auctions
                    .Include(a => a.Bids)
                    .FirstOrDefaultAsync(a => a.Id == auctionId, cancellationToken);

            if (auction is null) return Result<BidDto>.NotFound($"Auction {auctionId} not found");

            var result = auction.PlaceBid(
                bidderId: bidderId,
                amount: request.Amount,
                now: timeProvider.GetUtcNow(),
                minIncrement: rules.MinIncrement);

            if (!result.IsSuccess)
            {
                if (attempt > 0 && result.Error.Value == ErrorType.Validation) return Result<BidDto>.Conflict($"Auction price changed to {auction.CurrentPrice} while your bid was being placed. Minimum bid is now {auction.CurrentPrice + rules.MinIncrement}.");
                return Result<BidDto>.Failure(result.Error.Value, result.Message);
            }
            try
            {
                await db.SaveChangesAsync(cancellationToken);
                var message = new BidPlacedMessage
                (
                    AuctionId: auctionId,
                    CurrentPrice: auction.CurrentPrice,
                    PlacedAt: result.Value!.PlacedAt
                );
                await notifier.BidPlacedAsync(message, cancellationToken);
                return Result<BidDto>.Success(result.Value!.ToDto());
            }
            catch (DbUpdateConcurrencyException)
            {
                db.ChangeTracker.Clear();
            }
        }
        return Result<BidDto>.Conflict("Auction is being bid on heavily right now. Please try again.");
    }
}
