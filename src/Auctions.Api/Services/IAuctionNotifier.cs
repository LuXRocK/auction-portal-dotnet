using Auctions.Shared.Notifications;

namespace Auctions.Api.Services;

public interface IAuctionNotifier
{
    Task BidPlacedAsync(BidPlacedMessage message, CancellationToken cancellationToken);
}