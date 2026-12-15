namespace Auctions.Shared.Notifications;

public record AuctionEndedMessage(
    int AuctionId,
    decimal FinalPrice,
    bool HasWinner);