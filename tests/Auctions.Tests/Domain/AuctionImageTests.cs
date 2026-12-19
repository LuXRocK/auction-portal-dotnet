using Auctions.Api.Domain;

namespace Auctions.Tests.Domain;

public class AuctionImageTests
{
    private readonly DateTimeOffset now = new(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);
    private const decimal minIncrement = 5m;
    private const int maxImages = 10;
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

    private AuctionImage AddImageWithId(Auction auction, int id)
    {
        var result = auction.AddImage("Seller", $"{id}.jpg", maxImages, now);
        Assert.True(result.IsSuccess);
        result.Value!.Id = id;
        return result.Value;
    }

    [Fact]  
    public void AddImage_ValidData_AddsImage()
    {
        var auction = CreateActiveAuction();

        var result = auction.AddImage("Seller", "a.jpg", maxImages, now);

        Assert.True(result.IsSuccess);
        Assert.Single(auction.Images);
        Assert.Equal("a.jpg", result.Value!.FileName);
        Assert.Equal(1, result.Value!.Order);
    }

    [Fact]
    public void AddImage_NotOwner_ReturnsForbidden()
    {
        var auction = CreateActiveAuction();

        var result = auction.AddImage("notSeller", "a.jpg", maxImages, now);

        Assert.True(!result.IsSuccess);
        Assert.Empty(auction.Images);
        Assert.Equal(ErrorType.Forbidden, result.Error);
    }

    [Theory]
    [InlineData(AuctionStatus.Cancelled)]
    [InlineData(AuctionStatus.Ended)]
    public void AddImage_NotActive_ReturnsValidation(AuctionStatus status)
    {
        var auction = CreateActiveAuction(status: status);

        var result = auction.AddImage("Seller", "a.jpg", maxImages, now);

        Assert.True(!result.IsSuccess);
        Assert.Empty(auction.Images);
        Assert.Equal(ErrorType.Validation, result.Error);
    }

    [Fact]
    public void AddImage_EndsAtEqualToNow_ReturnsValidation()
    {
        var auction = CreateActiveAuction();

        var result = auction.AddImage("Seller", "a.jpg", maxImages, auction.EndsAt);

        Assert.True(!result.IsSuccess);
        Assert.Empty(auction.Images);
        Assert.Equal(ErrorType.Validation, result.Error);
    }

    [Fact]
    public void AddImage_WithBids_ReturnsValidation()
    {
        var auction = CreateActiveAuction();
        var bid = auction.PlaceBid("bidder", 100, now, minIncrement);
        Assert.True(bid.IsSuccess);

        var result = auction.AddImage("Seller", "a.jpg", maxImages, now);

        Assert.True(!result.IsSuccess);
        Assert.Empty(auction.Images);
        Assert.Equal(ErrorType.Validation, result.Error);
    }

    [Fact]
    public void AddImage_LimitReached_ReturnsValidation()
    {
        var auction = CreateActiveAuction();

        var img1 = auction.AddImage("Seller", "a.jpg", 2, now);
        var img2 = auction.AddImage("Seller", "b.jpg", 2, now);
        Assert.True(img1.IsSuccess);
        Assert.True(img2.IsSuccess);

        var result = auction.AddImage("Seller", "c.jpg", 2, now);

        Assert.True(!result.IsSuccess);
        Assert.Equal(2, auction.Images.Count);
        Assert.Equal(ErrorType.Validation, result.Error);
    }

    [Fact]
    public void AddImage_AfterRemoval_OrderIsUnique()
    {
        var auction = CreateActiveAuction();

        AddImageWithId(auction, 1);
        AddImageWithId(auction, 2);
        AddImageWithId(auction, 3);

        auction.RemoveImage("Seller", 2, now);

        var result = auction.AddImage("Seller", "d.jpg", maxImages, now);
        Assert.True(result.IsSuccess);
        Assert.Equal(3, auction.Images.Count); 
        Assert.Distinct(auction.Images.Select(i => i.Order));
    }

    [Fact]
    public void RemoveImage_ExistingImage_RemovesIt()
    {
        var auction = CreateActiveAuction();

        AddImageWithId(auction, 1);
        AddImageWithId(auction, 2);

        var result = auction.RemoveImage("Seller", 1, now);

        Assert.True(result.IsSuccess);
        Assert.Single(auction.Images);
        Assert.Equal("1.jpg", result.Value!.FileName);
        Assert.Equal("2.jpg", auction.Images.First().FileName);
    }

    [Fact]
    public void RemoveImage_UnknownId_ReturnsNotFound()
    {
        var auction = CreateActiveAuction();

        AddImageWithId(auction, 1);

        var result = auction.RemoveImage("Seller", 99, now);

        Assert.True(!result.IsSuccess);
        Assert.Single(auction.Images);
        Assert.Equal(ErrorType.NotFound, result.Error);
    }

    [Fact]
    public void RemoveImage_NotOwner_ReturnsForbidden()
    {
        var auction = CreateActiveAuction();

        AddImageWithId(auction, 1);

        var result = auction.RemoveImage("notSeller", 1, now);

        Assert.True(!result.IsSuccess);
        Assert.Single(auction.Images);
        Assert.Equal(ErrorType.Forbidden, result.Error);
    }

    [Fact]
    public void RemoveImage_WithBids_ReturnsValidation()
    {
        var auction = CreateActiveAuction();

        AddImageWithId(auction, 1);
        var bid = auction.PlaceBid("bidder", 100, now, minIncrement);
        Assert.True(bid.IsSuccess);

        var result = auction.RemoveImage("Seller", 1, now);

        Assert.True(!result.IsSuccess);
        Assert.Single(auction.Images);
        Assert.Equal(ErrorType.Validation, result.Error);
    }
}