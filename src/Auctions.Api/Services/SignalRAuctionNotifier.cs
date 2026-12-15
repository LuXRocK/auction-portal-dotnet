using Auctions.Api.Hubs;
using Auctions.Shared.Notifications;
using Microsoft.AspNetCore.SignalR;

namespace Auctions.Api.Services;

public class SignalRAuctionNotifier(IHubContext<AuctionHub> hubContext) : IAuctionNotifier
{
    public async Task BidPlacedAsync(BidPlacedMessage message, CancellationToken cancellationToken)
    {
        await hubContext.Clients.Group(AuctionHub.GetGroupName(message.AuctionId)).SendAsync(AuctionHubEvents.BidPlaced, message, cancellationToken);
    }

    public async Task AuctionEndedAsync(AuctionEndedMessage message, CancellationToken cancellationToken)
    {
        await hubContext.Clients.Group(AuctionHub.GetGroupName(message.AuctionId)).SendAsync(AuctionHubEvents.AuctionEnded, message, cancellationToken);
    }
}
