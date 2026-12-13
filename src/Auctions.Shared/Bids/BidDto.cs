namespace Auctions.Shared.Bids;

public record BidDto(
    int Id,
    int AuctionId,
    decimal Amount,
    DateTimeOffset PlacedAt);