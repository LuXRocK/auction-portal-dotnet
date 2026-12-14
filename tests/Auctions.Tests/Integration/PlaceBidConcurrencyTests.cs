using Auctions.Api.Data;
using Auctions.Api.Domain;
using Auctions.Api.Services;
using Auctions.Shared.Auctions;
using Auctions.Shared.Bids;
using Microsoft.AspNetCore.Identity;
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
        var sellerId = await CreateUserAsync("seller");
        var bidderIds = new List<string>();
        for (int i = 0; i < BidderCount; i++)
        {
            bidderIds.Add(await CreateUserAsync($"bidder{i}"));
        }
        var auctionId = await CreateAuctionAsync(sellerId);

        //Act
        var tasks = new List<Task<Result<BidDto>>>();
        for (int i = 0; i < BidderCount; i++)
        {
            tasks.Add(PlaceBidInNewScopeAsync(bidderIds[i], auctionId, 100 + i * 5));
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

    private async Task<Result<BidDto>> PlaceBidInNewScopeAsync(string bidderId, int auctionId, decimal amount)
    {
        using var scope = factory.Services.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<AuctionService>();
        return await service.PlaceBidAsync(bidderId, auctionId, new PlaceBidRequest { Amount = amount }, CancellationToken.None);
    }

    private async Task<string> CreateUserAsync(string name)
    {
        using var scope = factory.Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var user = new ApplicationUser { UserName = $"{name}@test.pl", Email = $"{name}@test.pl" };
        var result = await userManager.CreateAsync(user);
        Assert.True(result.Succeeded);
        return user.Id;
    }

    private async Task<int> CreateAuctionAsync(string sellerId)
    {
        using var scope = factory.Services.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<AuctionService>();
        var request = new CreateAuctionRequest
        {
            Title = "Gitara",
            Description = "Gitara akustyczna",
            StartingPrice = 100m,
            DurationDays = 7
        };
        var result = await service.CreateAsync(sellerId, request, CancellationToken.None);
        Assert.True(result.IsSuccess);
        return result.Value!.Id;
    }
}