namespace Auctions.Shared.Notifications;

public record BidPlacedMessage(
    int AuctionId,
    decimal CurrentPrice,
    DateTimeOffset PlacedAt);