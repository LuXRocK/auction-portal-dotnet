using Auctions.Api.Domain;
using System.Security.Cryptography;

namespace Auctions.Tests.Domain;

public class AuctionUpdateDetailsTests
{
    private readonly DateTimeOffset now = new(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);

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
    public void UpdateDetails_ValidData_UpdatesDetails()
    {
        //Arrange
        var auction = CreateActiveAuction();
        var startsAt = auction.StartsAt;
        var endsAt = auction.EndsAt;
        //Act
        var result = auction.UpdateDetails(auction.SellerId, "   Rower górski   ", "Rower górski, mało używany", 150m, now);

        //Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("Rower górski", auction.Title);
        Assert.Equal("Rower górski, mało używany", auction.Description);
        Assert.Equal(150m, auction.StartingPrice);
        Assert.Equal(150m, auction.CurrentPrice);
        Assert.Equal(startsAt, auction.StartsAt);
        Assert.Equal(endsAt, auction.EndsAt);
        Assert.Equal(AuctionStatus.Active, auction.Status);
    }

    [Theory]
    [InlineData(AuctionStatus.Ended)]
    [InlineData(AuctionStatus.Cancelled)]
    public void UpdateDetails_AuctionNotActive_ReturnsValidation(AuctionStatus status)
    {
        var auction = CreateActiveAuction(status);

        var result = auction.UpdateDetails(auction.SellerId, "Rower górski", "Rower górski, mało używany", 150m, now);

        Assert.True(!result.IsSuccess);
        Assert.Equal(ErrorType.Validation, result.Error);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    public void UpdateDetails_AuctionAlreadyEnded_ReturnsValidation(int minutes)
    {
        var auction = CreateActiveAuction(endsAt: now.AddMinutes(minutes));

        var result = auction.UpdateDetails(auction.SellerId, "Rower górski", "Rower górski, mało używany", 150m, now);

        Assert.True(!result.IsSuccess);
        Assert.Equal(ErrorType.Validation, result.Error);
    }

    [Fact]
    public void UpdateDetails_AuctionEndsInFuture_ReturnsSuccess()
    {
        var auction = CreateActiveAuction(endsAt: now.AddMinutes(1));

        var result = auction.UpdateDetails(auction.SellerId, "Rower górski", "Rower górski, mało używany", 150m, now);

        Assert.True(result.IsSuccess);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-0.01)]
    public void UpdateDetails_InvalidStartingPrice_ReturnsValidation(double price)
    {
        var auction = CreateActiveAuction();

        var result = auction.UpdateDetails(auction.SellerId, "Rower górski", "Rower górski, mało używany", (decimal)price, now);

        Assert.True(!result.IsSuccess);
        Assert.Equal(ErrorType.Validation, result.Error);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void UpdateDetails_EmptyTitle_ReturnsValidation(string title)
    {
        var auction = CreateActiveAuction();

        var result = auction.UpdateDetails(auction.SellerId, title, "Rower górski, mało używany", 150m, now);

        Assert.True(!result.IsSuccess);
        Assert.Equal(ErrorType.Validation, result.Error);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void UpdateDetails_EmptyDescription_ReturnsValidation(string description)
    {
        var auction = CreateActiveAuction();

        var result = auction.UpdateDetails(auction.SellerId, "Rower górski", description, 150m, now);

        Assert.True(!result.IsSuccess);
        Assert.Equal(ErrorType.Validation, result.Error);
    }

    [Theory]
    [InlineData("User")]
    [InlineData("Seler")]
    [InlineData("seller")]
    [InlineData("")]
    [InlineData("   ")]
    public void UpdateDetails_ForeignUser_ReturnsForbidden(string foreignUser)
    {
        var auction = CreateActiveAuction();

        var result = auction.UpdateDetails(foreignUser, "Rower górski", "Rower górski, mało używany", 150m, now);

        Assert.True(!result.IsSuccess);
        Assert.Equal(ErrorType.Forbidden, result.Error);
    }

    [Theory]
    [InlineData("User")]
    [InlineData("Seler")]
    [InlineData("seller")]
    [InlineData("")]
    [InlineData("   ")]
    public void UpdateDetails_ForeignUserEndedAuction_ReturnsForbidden(string foreignUser)
    {
        var auction = CreateActiveAuction(endsAt: now.AddMinutes(-1));

        var result = auction.UpdateDetails(foreignUser, "Rower górski", "Rower górski, mało używany", 150m, now);

        Assert.True(!result.IsSuccess);
        Assert.Equal(ErrorType.Forbidden, result.Error);
    }

    [Fact]
    public void UpdateDetails_AuctionHasBids_ReturnsValidation()
    {
        var auction = CreateActiveAuction();
        auction.PlaceBid("Bidder", auction.StartingPrice, now, 5);
        var startsAt = auction.StartsAt;
        var endsAt = auction.EndsAt;

        var result = auction.UpdateDetails("Seller", "Rower górski", "Rower, mało używany", 1020m, now);

        Assert.True(!result.IsSuccess);
        Assert.Equal(ErrorType.Validation, result.Error);
        Assert.Equal("Rower", auction.Title);
        Assert.Equal("Rower miejski", auction.Description);
        Assert.Equal(100m, auction.StartingPrice);
        Assert.Equal(100m, auction.CurrentPrice);
        Assert.Equal(startsAt, auction.StartsAt);
        Assert.Equal(endsAt, auction.EndsAt);
        Assert.Equal(AuctionStatus.Active, auction.Status);
    }
}
