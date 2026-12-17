using Auctions.Api.Data;
using Auctions.Api.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Auctions.Tests.Integration;

public class AuctionClosingTests : IClassFixture<AuctionsApiFactory>
{
    private readonly AuctionsApiFactory _factory;

    public AuctionClosingTests(AuctionsApiFactory factory)
    {
        _factory = factory;
        _factory.EmailSender.Sent.Clear();
        _factory.EmailSender.ShouldFail = false;
    }

    [Fact]
    public async Task CloseEndedAuctions_WithBids_SetsWinnerAndSendsEmails()
    {
        var sellerId = await _factory.CreateUserAsync("seller1");
        var bidderId1 = await _factory.CreateUserAsync("bidder1");
        var bidderId2 = await _factory.CreateUserAsync("bidder2");
        var auctionId = await _factory.CreateAuctionAsync(sellerId);
        var placeBid1 = await _factory.PlaceBidInNewScopeAsync(bidderId1, auctionId, 100);
        var placeBid2 = await _factory.PlaceBidInNewScopeAsync(bidderId2, auctionId, 120);
        Assert.True(placeBid1.IsSuccess);
        Assert.True(placeBid2.IsSuccess);
        await _factory.EndAuctionAsync(auctionId);

        await _factory.CloseEndedAuctionsInNewScopeAsync();

        var auction = await _factory.GetAuctionAsync(auctionId);
        Assert.Equal(AuctionStatus.Ended, auction.Status);
        Assert.Equal(bidderId2, auction.WinnerId);

        var emails = _factory.EmailSender.Sent;
        Assert.Equal(2, emails.Count);
        Assert.Contains(emails, e => e.Recipient == "seller1@test.pl");
        Assert.Contains(emails, e => e.Recipient == "bidder2@test.pl");
    }

    [Fact]
    public async Task CloseEndedAuctions_NoBids_SendsEmailOnlyToSeller()
    {
        var sellerId = await _factory.CreateUserAsync("seller2");
        var auctionId = await _factory.CreateAuctionAsync(sellerId);
        await _factory.EndAuctionAsync(auctionId);

        await _factory.CloseEndedAuctionsInNewScopeAsync();

        var auction = await _factory.GetAuctionAsync(auctionId);
        Assert.Equal(AuctionStatus.Ended, auction.Status);
        Assert.Null(auction.WinnerId);

        var emails = _factory.EmailSender.Sent;
        Assert.Single(emails);
        Assert.Contains(emails, e => e.Recipient == "seller2@test.pl");
    }

    [Fact]
    public async Task CloseEndedAuctions_EmailFails_AuctionStaysClosed()
    {
        _factory.EmailSender.ShouldFail = true;
        var sellerId = await _factory.CreateUserAsync("seller3");
        var auctionId = await _factory.CreateAuctionAsync(sellerId);
        var bidderId = await _factory.CreateUserAsync("bidder3");
        var placeBid = await _factory.PlaceBidInNewScopeAsync(bidderId, auctionId, 100);
        Assert.True(placeBid.IsSuccess);

        await _factory.EndAuctionAsync(auctionId);

        await _factory.CloseEndedAuctionsInNewScopeAsync();

        var auction = await _factory.GetAuctionAsync(auctionId);
        Assert.Equal(AuctionStatus.Ended, auction.Status);
        Assert.Equal(bidderId, auction.WinnerId);

        var emails = _factory.EmailSender.Sent;
        Assert.Empty(emails);
    }
}