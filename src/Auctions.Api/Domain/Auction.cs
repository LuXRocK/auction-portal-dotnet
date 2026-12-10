using System.ComponentModel.DataAnnotations;

namespace Auctions.Api.Domain;

public class Auction
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description {  get; set; } = string.Empty;
    public string SellerId { get; set; } = string.Empty;
    public decimal StartingPrice { get; set; }
    public decimal CurrentPrice { get; set; }
    public DateTimeOffset StartsAt { get; set; }
    public DateTimeOffset EndsAt { get; set; }
    public AuctionStatus Status { get; set; } = AuctionStatus.Active;

    // Concurrency token: mapped to PostgreSQL system column xmin
    [Timestamp]
    public uint Version { get; set; }


    public static Result<Auction> Create(
        string sellerId,
        string title,
        string description,
        decimal startingPrice,
        int durationDays,
        int minDurationDays,
        int maxDurationDays,
        DateTimeOffset now)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sellerId);
        if (string.IsNullOrWhiteSpace(title)) return Result<Auction>.Invalid("Title can't be empty.");
        if (string.IsNullOrWhiteSpace(description)) return Result<Auction>.Invalid("Description can't be empty.");
        if (startingPrice <= 0) return Result<Auction>.Invalid("Starting price must be greater than zero.");
        if (durationDays < minDurationDays || durationDays > maxDurationDays) return Result<Auction>.Invalid($"Duration must be between {minDurationDays} and {maxDurationDays} days.");

        var auction = new Auction
        {
            SellerId = sellerId,
            Title = title.Trim(),
            Description = description.Trim(),
            StartingPrice = startingPrice,
            CurrentPrice = startingPrice,
            StartsAt = now,
            EndsAt = now.AddDays(durationDays),
            Status = AuctionStatus.Active
        };

        return Result<Auction>.Success(auction);
    }

    public Result<Auction> UpdateDetails(
        string userId,
        string title,
        string description,
        decimal startingPrice,
        DateTimeOffset now)
    {
        if (userId != SellerId) return Result<Auction>.Forbidden("Only the owner can update auction.");
        if (Status != AuctionStatus.Active || EndsAt <= now) return Result<Auction>.Invalid("Only active auctions can be edited.");
        if (string.IsNullOrWhiteSpace(title)) return Result<Auction>.Invalid("Title can't be empty.");
        if (string.IsNullOrWhiteSpace(description)) return Result<Auction>.Invalid("Description can't be empty.");
        if (startingPrice <= 0) return Result<Auction>.Invalid("Starting price must be greater than zero.");

        //TODO: block editing when the auction alredy has bids

        Title = title.Trim();
        Description = description.Trim();
        StartingPrice = startingPrice;
        CurrentPrice = startingPrice;

        return Result<Auction>.Success(this);
    }
}

