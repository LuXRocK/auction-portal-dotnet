using Auctions.Api.Domain;

namespace Auctions.Tests.Domain;

public class AuctionPlaceBidTests
{
    private readonly DateTimeOffset now = new(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);
    private const decimal minIncrement = 5m;
    private Auction CreateActiveAuction(
        AuctionStatus status = AuctionStatus.Active,
        DateTimeOffset? endsAt = null)
    {
        return new Auction
        {
            SellerId = "Seller",
            Title = "Rower",
            Description = "Rower miejski",
            StartingPrice = 100m,
            CurrentPrice = 100m,
            StartsAt = now.AddDays(-10),
            EndsAt = endsAt ?? now.AddDays(10),
            Status = status
        };
    }

    [Fact]
    public void PlaceBid_ValidFirstBid_ReturnsSuccess()
    {
        var auction = CreateActiveAuction();
        var amount = auction.StartingPrice + 10;

        var result = auction.PlaceBid("Bidder", amount, now, minIncrement);

        Assert.True(result.IsSuccess);
        Assert.Equal(amount, auction.CurrentPrice);
        Assert.Single(auction.Bids);
        Assert.Equal("Bidder", auction.Bids.Single().BidderId);
        Assert.Equal(amount, auction.Bids.Single().Amount);
    }

    [Fact]
    public void PlaceBid_FirstBidEqualToStartingPrice_ReturnsSuccess()
    {
        var auction = CreateActiveAuction();
        var amount = auction.StartingPrice;

        var result = auction.PlaceBid("Bidder", amount, now, minIncrement);

        Assert.True(result.IsSuccess);
    }

    [Fact]
    public void PlaceBid_FirstBidLessThanStartingPrice_ReturnsValidation()
    {
        var auction = CreateActiveAuction();
        var amount = auction.StartingPrice - 1;

        var result = auction.PlaceBid("Bidder", amount, now, minIncrement);

        Assert.True(!result.IsSuccess);
        Assert.Equal(ErrorType.Validation, result.Error);
    }

    [Fact]
    public void PlaceBid_BidEqualToCurrentPricePlusMinIncrement_ReturnsSuccess()
    {
        var auction = CreateActiveAuction();
        var setup = auction.PlaceBid("Bidder1", auction.StartingPrice, now, minIncrement);
        var amount = auction.CurrentPrice + minIncrement;

        var result = auction.PlaceBid("Bidder", amount, now, minIncrement);

        Assert.True(setup.IsSuccess);
        Assert.True(result.IsSuccess);
    }

    [Fact]
    public void PlaceBid_BidLessThanCurrentPricePlusMinIncrement_ReturnsValidation()
    {
        var auction = CreateActiveAuction();
        var setup = auction.PlaceBid("Bidder1", auction.StartingPrice, now, minIncrement);
        var amount = auction.CurrentPrice + (minIncrement - 0.01m);

        var result = auction.PlaceBid("Bidder", amount, now, minIncrement);

        Assert.True(setup.IsSuccess);
        Assert.True(!result.IsSuccess);
        Assert.Equal(ErrorType.Validation, result.Error);
    }

    [Fact]
    public void PlaceBid_BidderIsSeller_ReturnsForbidden()
    {
        var auction = CreateActiveAuction();
        var setup = auction.PlaceBid("Bidder1", auction.StartingPrice, now, minIncrement);
        var amount = auction.CurrentPrice + minIncrement;

        var result = auction.PlaceBid(auction.SellerId, amount, now, minIncrement);
        
        Assert.True(setup.IsSuccess);
        Assert.True(!result.IsSuccess);
        Assert.Equal(ErrorType.Forbidden, result.Error);
    }

    [Theory]
    [InlineData(AuctionStatus.Cancelled)]
    [InlineData(AuctionStatus.Ended)]
    public void PlaceBid_AuctionStatusNotActive_ReturnsValidation(AuctionStatus status)
    {
        var auction = CreateActiveAuction(status: status);
        var amount = auction.CurrentPrice + minIncrement;

        var result = auction.PlaceBid("Bidder", amount, now, minIncrement);

        Assert.True(!result.IsSuccess);
        Assert.Equal(ErrorType.Validation, result.Error);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void PlaceBid_AuctionEnded_ReturnsValidation(int minutes)
    {
        var auction = CreateActiveAuction(endsAt: now.AddMinutes(minutes));
        var amount = auction.CurrentPrice + minIncrement;

        var result = auction.PlaceBid("Bidder", amount, now, minIncrement);

        Assert.True(!result.IsSuccess);
        Assert.Equal(ErrorType.Validation, result.Error);
    }

    [Fact]
    public void PlaceBid_BidderIsCurrentLeader_ReturnsValidation()
    {
        var auction = CreateActiveAuction();
        auction.PlaceBid("Bidder1", auction.StartingPrice, now, minIncrement);
        var amount = auction.CurrentPrice + minIncrement;

        var result = auction.PlaceBid(auction.Bids.Single().BidderId, amount, now, minIncrement);

        Assert.True(!result.IsSuccess);
        Assert.Equal(ErrorType.Validation, result.Error);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void PlaceBid_EmptyOrNullBidderId_ThrowsArgumentException(string? bidder)
    {
        var auction = CreateActiveAuction();
        var amount = auction.CurrentPrice + minIncrement;


        Assert.ThrowsAny<ArgumentException>(() => auction.PlaceBid(bidder!, amount, now, minIncrement));
    }
}