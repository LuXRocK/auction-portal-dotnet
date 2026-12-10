using Auctions.Api.Domain;

namespace Auctions.Tests.Domain;

public class AuctionCreateTests
{
    private readonly DateTimeOffset now = new(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Create_ValidData_ReturnsSuccess()
    {
        // Arrange
        var sellerId = "Seller";
        var title = "   Rower   ";
        var description = "Rower miejski";
        var startingPrice = 100m;
        var durationDays = 10;

        //Act
        var result = Auction.Create(sellerId, title, description, startingPrice, durationDays, 1, 30, now);

        //Assert
        Assert.True(result.IsSuccess);

        var auction = result.Value!;
        Assert.Equal("Seller", auction.SellerId);
        Assert.Equal("Rower", auction.Title);
        Assert.Equal("Rower miejski", auction.Description);
        Assert.Equal(100m, auction.CurrentPrice);
        Assert.Equal(now, auction.StartsAt);
        Assert.Equal(now.AddDays(10), auction.EndsAt);
        Assert.Equal(AuctionStatus.Active, auction.Status);
    }

    [Theory]
    [InlineData(-5)]
    [InlineData(-0.1)]
    [InlineData(0)]
    public void Create_InvalidStartingPrice_ReturnsValidation(double input)
    {
        var sellerId = "Seller";
        var title = "   Rower   ";
        var description = "Rower miejski";
        var startingPrice = input;
        var durationDays = 10;

        var result = Auction.Create(sellerId, title, description, (decimal)startingPrice, durationDays, 1, 30, now);

        Assert.True(!result.IsSuccess);
        Assert.Equal(ErrorType.Validation, result.Error);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(31)]
    public void Create_DurationOutOfRange_ReturnsValidation(int input)
    {
        var sellerId = "Seller";
        var title = "Rower";
        var description = "Rower miejski";
        var startingPrice = 100m;
        var durationDays = input;

        var result = Auction.Create(sellerId, title, description, startingPrice, durationDays, 1, 30, now);

        Assert.True(!result.IsSuccess);
        Assert.Equal(ErrorType.Validation, result.Error);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(30)]
    public void Create_DurationInRange_ReturnsSuccess(int input)
    {
        var sellerId = "Seller";
        var title = "Rower";
        var description = "Rower miejski";
        var startingPrice = 100m;
        var durationDays = input;

        var result = Auction.Create(sellerId, title, description, startingPrice, durationDays, 1, 30, now);

        Assert.True(result.IsSuccess);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_EmptyTitle_ReturnsValidation(string input)
    {
        var sellerId = "Seller";
        var title = input;
        var description = "Rower miejski";
        var startingPrice = 100m;
        var durationDays = 10;

        var result = Auction.Create(sellerId, title, description, startingPrice, durationDays, 1, 30, now);

        Assert.True(!result.IsSuccess);
        Assert.Equal(ErrorType.Validation, result.Error);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_EmptyDescription_ReturnsValidation(string input)
    {
        var sellerId = "Seller";
        var title = "Rower";
        var description = input;
        var startingPrice = 100m;
        var durationDays = 10;

        var result = Auction.Create(sellerId, title, description, startingPrice, durationDays, 1, 30, now);

        Assert.True(!result.IsSuccess);
        Assert.Equal(ErrorType.Validation, result.Error);
    }

    [Fact]
    public void Create_StartingPriceInRangeEdgeCase_ReturnsSuccess()
    {
        var sellerId = "Seller";
        var title = "Rower";
        var description = "Rower miejski";
        var startingPrice = 0.01m;
        var durationDays = 10;

        var result = Auction.Create(sellerId, title, description, startingPrice, durationDays, 1, 30, now);

        Assert.True(result.IsSuccess);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Create_SellerIdIsNullOrWhitespace_ThrowsException(string? input)
    {
        var sellerId = input;
        var title = "Rower";
        var description = "Rower miejski";
        var startingPrice = 100m;
        var durationDays = 10;

        Assert.ThrowsAny<ArgumentException>(() => Auction.Create(sellerId!, title, description, startingPrice, durationDays, 1, 30, now));
    }
}
