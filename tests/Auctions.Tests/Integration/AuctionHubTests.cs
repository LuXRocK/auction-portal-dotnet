using Auctions.Api.Hubs;
using Auctions.Shared.Notifications;
using Microsoft.AspNetCore.Http.Connections;
using Microsoft.AspNetCore.SignalR.Client;

namespace Auctions.Tests.Integration;

public class AuctionHubTests(AuctionsApiFactory factory) : IClassFixture<AuctionsApiFactory>
{
    [Fact]
    public async Task PlaceBid_ViewerJoinedAuction_ReceivesBidPlaced()
    {
        //Arrange 
        var sellerId = await factory.CreateUserAsync("seller");
        var bidderId = await factory.CreateUserAsync("bidder");
        var auctionId = await factory.CreateAuctionAsync(sellerId);

        await using var connection = CreateHubConnection();
        var received = new TaskCompletionSource<BidPlacedMessage>();
        connection.On<BidPlacedMessage>(AuctionHubEvents.BidPlaced, message => received.TrySetResult(message));

        await connection.StartAsync();
        await connection.InvokeAsync(nameof(AuctionHub.JoinAuction), auctionId);

        //Act 
        var result = await factory.PlaceBidInNewScopeAsync(bidderId, auctionId, 120);

        //Assert
        var message = await received.Task.WaitAsync(TimeSpan.FromSeconds(5));

        Assert.True(result.IsSuccess);
        Assert.Equal(auctionId , message.AuctionId);
        Assert.Equal(120, message.CurrentPrice);
    }

    private HubConnection CreateHubConnection()
    {
        return new HubConnectionBuilder()
            .WithUrl(new Uri(factory.Server.BaseAddress, "/hubs/auctions"), options =>
            {
                options.HttpMessageHandlerFactory = _ => factory.Server.CreateHandler();
                options.Transports = HttpTransportType.LongPolling;
            })
            .Build();
    }
}