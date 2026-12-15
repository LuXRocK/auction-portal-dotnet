using Auctions.Api.Data;
using Auctions.Api.Domain;
using Auctions.Shared.Bids;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Auctions.Tests.Integration;

public class PlaceBidConcurrencyTests(AuctionsApiFactory factory) : IClassFixture<AuctionsApiFactory>
{
    private const int BidderCount = 10;

    [Fact]
    public async Task PlaceBid_ParallelBids_KeepsConsistentState()
    {
        //Arrange
        var sellerId = await factory.CreateUserAsync("seller");
        var bidderIds = new List<string>();
        for (int i = 0; i < BidderCount; i++)
        {
            bidderIds.Add(await factory.CreateUserAsync($"bidder{i}"));
        }
        var auctionId = await factory.CreateAuctionAsync(sellerId);

        //Act
        var tasks = new List<Task<Result<BidDto>>>();
        for (int i = 0; i < BidderCount; i++)
        {
            tasks.Add(factory.PlaceBidInNewScopeAsync(bidderIds[i], auctionId, 100 + i * 5));
        }
        var results = await Task.WhenAll(tasks);

        //Assert
        Assert.All(results, r => Assert.True(r.IsSuccess || r.Error.Value == ErrorType.Validation || r.Error.Value == ErrorType.Conflict));
        Assert.Contains(results, r => r.IsSuccess);


        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var auction = await db.Auctions
            .Include(a => a.Bids)
            .SingleAsync(a => a.Id == auctionId);

        var successes = results.Where(r => r.IsSuccess).ToList();
        Assert.Equal(successes.Count, auction.Bids.Count);

        var highestAccepted = successes.Max(r => r.Value!.Amount);
        Assert.Equal(highestAccepted, auction.CurrentPrice);
    }
}