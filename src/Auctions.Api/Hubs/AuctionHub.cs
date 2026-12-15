using Microsoft.AspNetCore.SignalR;

namespace Auctions.Api.Hubs;

public class AuctionHub : Hub
{
    public static string GetGroupName(int auctionId)
    {
        return $"auction-{auctionId}";
    }

    public async Task JoinAuction(int auctionId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, GetGroupName(auctionId));
    }

    public async Task LeaveAuction(int auctionId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, GetGroupName(auctionId));
    }
}