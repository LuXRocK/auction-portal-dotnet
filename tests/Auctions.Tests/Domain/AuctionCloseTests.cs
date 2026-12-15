using Auctions.Api.Domain;

namespace Auctions.Tests.Domain;

public class AuctionCloseTests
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
    public void Close_WithBids_SetsEndedAndWinner()
    {
        var auction = CreateActiveAuction();
        var result1 = auction.PlaceBid("Bidder1", 100m, now, minIncrement);
        var result2 = auction.PlaceBid("Bidder2", 120m, now, minIncrement);

        var result = auction.Close(auction.EndsAt.AddDays(1));

        Assert.True(result1.IsSuccess);
        Assert.True(result2.IsSuccess);
        Assert.True(result.IsSuccess);
        Assert.Equal(AuctionStatus.Ended, result.Value!.Status);
        Assert.Equal("Bidder2", result.Value!.WinnerId);
    }

    [Fact]
    public void Close_NoBids_SetsEndedWithoutWinner()
    {
        var auction = CreateActiveAuction();

        var result = auction.Close(auction.EndsAt.AddDays(1));

        Assert.True(result.IsSuccess);
        Assert.Equal(AuctionStatus.Ended, result.Value!.Status);
        Assert.Null(result.Value!.WinnerId);
    }

    [Fact]
    public void Close_EndsAtEqualToNow_ReturnsSuccess()
    {
        var auction = CreateActiveAuction();

        var result = auction.Close(auction.EndsAt);

        Assert.True(result.IsSuccess);
    }

    [Fact]
    public void Close_NotEndedYet_ReturnsValidation()
    {
        var auction = CreateActiveAuction();

        var result = auction.Close(now);

        Assert.True(!result.IsSuccess);
        Assert.Equal(ErrorType.Validation, result.Error);
        Assert.Equal(AuctionStatus.Active, auction.Status);
    }

    [Theory]
    [InlineData(AuctionStatus.Cancelled)]
    [InlineData(AuctionStatus.Ended)]
    public void Close_NotActive_ReturnsValidation(AuctionStatus status)
    {
        var auction = CreateActiveAuction(status: status);

        var result = auction.Close(auction.EndsAt.AddDays(1));

        Assert.True(!result.IsSuccess);
        Assert.Equal(status, auction.Status);
        Assert.Equal(ErrorType.Validation, result.Error);
    }
}
