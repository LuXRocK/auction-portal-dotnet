using System.ComponentModel.DataAnnotations;

namespace Auctions.Api.Domain;

public class Auction
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string SellerId { get; set; } = string.Empty;
    public decimal StartingPrice { get; set; }
    public decimal CurrentPrice { get; set; }
    public DateTimeOffset StartsAt { get; set; }
    public DateTimeOffset EndsAt { get; set; }
    public AuctionStatus Status { get; set; } = AuctionStatus.Active;
    private readonly List<Bid> _bids = [];
    public IReadOnlyCollection<Bid> Bids => _bids;
    public string? WinnerId { get; set; }
    private readonly List<AuctionImage> _images = [];
    public IReadOnlyCollection<AuctionImage> Images => _images;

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
        if (userId != SellerId) return Result<Auction>.Forbidden("Only the seller can update auction.");
        if (Status != AuctionStatus.Active || EndsAt <= now) return Result<Auction>.Invalid("Only active auctions can be edited.");
        if (_bids.Count != 0) return Result<Auction>.Invalid("Cannot edit auction that already has bids.");
        if (string.IsNullOrWhiteSpace(title)) return Result<Auction>.Invalid("Title can't be empty.");
        if (string.IsNullOrWhiteSpace(description)) return Result<Auction>.Invalid("Description can't be empty.");
        if (startingPrice <= 0) return Result<Auction>.Invalid("Starting price must be greater than zero.");

        Title = title.Trim();
        Description = description.Trim();
        StartingPrice = startingPrice;
        CurrentPrice = startingPrice;

        return Result<Auction>.Success(this);
    }

    public Result<Bid> PlaceBid(
        string bidderId,
        decimal amount,
        DateTimeOffset now,
        decimal minIncrement)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(bidderId);
        if (bidderId == SellerId) return Result<Bid>.Forbidden("Seller cannot bid on their own auction.");
        if (Status != AuctionStatus.Active || EndsAt <= now) return Result<Bid>.Invalid("Cannot bid on an inactive auction.");
        if (_bids.Count == 0)
        {
            if (amount < StartingPrice) return Result<Bid>.Invalid("First bid cannot be smaller than starting price.");
        }
        else
        {
            if (bidderId == _bids.MaxBy(bid => bid.Amount)!.BidderId) return Result<Bid>.Invalid("You are already the highest bidder.");
            if (amount < CurrentPrice + minIncrement) return Result<Bid>.Invalid($"Bid must be at least {CurrentPrice + minIncrement:0.00}.");
        }
        var bid = new Bid
        {
            Amount = amount,
            BidderId = bidderId,
            PlacedAt = now,
            AuctionId = Id
        };
        _bids.Add(bid);
        CurrentPrice = amount;
        return Result<Bid>.Success(bid);
    }

    public Result<Auction> Close(DateTimeOffset now)
    {
        if (Status != AuctionStatus.Active) return Result<Auction>.Invalid("Cannot close an auction that is not active.");
        if (EndsAt > now) return Result<Auction>.Invalid("Cannot close an auction that has not yet ended.");
        Status = AuctionStatus.Ended;
        WinnerId = _bids.MaxBy(bid => bid.Amount)?.BidderId;
        return Result<Auction>.Success(this);
    }

    public Result<AuctionImage> AddImage(string userId, string fileName, int maxImages, DateTimeOffset now)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);
        if (userId != SellerId) return Result<AuctionImage>.Forbidden("Only the seller can add images to this auction.");
        if (Status != AuctionStatus.Active || EndsAt <= now) return Result<AuctionImage>.Invalid("Images can only be added to an active auction.");
        if (_bids.Count != 0) return Result<AuctionImage>.Invalid("Images cannot be added once the auction has bids.");
        if (_images.Count >= maxImages) return Result<AuctionImage>.Invalid($"An auction can have at most {maxImages} images.");
        var order = _images.Count == 0 ? 1 : _images.Max(i => i.Order) + 1;
        var image = new AuctionImage
        {
            AuctionId = Id,
            FileName = fileName,
            Order = order
        };
        _images.Add(image);
        return Result<AuctionImage>.Success(image);
    }

    public Result<AuctionImage> RemoveImage(string userId, int imageId, DateTimeOffset now)
    {
        if (userId != SellerId) return Result<AuctionImage>.Forbidden("Only the seller can remove images from this auction.");
        if (Status != AuctionStatus.Active || EndsAt <= now) return Result<AuctionImage>.Invalid("Images can only be removed from an active auction.");
        if (_bids.Count != 0) return Result<AuctionImage>.Invalid("Images cannot be removed once the auction has bids.");
        var image = _images.Find(i => i.Id == imageId);
        if (image is null) return Result<AuctionImage>.NotFound($"Image {imageId} not found.");
        _images.Remove(image);
        return Result<AuctionImage>.Success(image);
    }
}

