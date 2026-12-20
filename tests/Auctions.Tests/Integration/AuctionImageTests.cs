using Auctions.Api.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Net;

namespace Auctions.Tests.Integration;

public class AuctionImageTests(AuctionsApiFactory factory) : IClassFixture<AuctionsApiFactory>
{
    private static readonly byte[] Jpeg = [0xFF, 0xD8, 0xFF, 1, 2, 3];

    [Fact]
    public async Task AddImage_ValidJpeg_SavesFileAndReturnsInAuction()
    {
        var sellerId = await factory.CreateUserAsync("imageSeller1");
        var auctionId = await factory.CreateAuctionAsync(sellerId);

        var result = await factory.AddImageInNewScopeAsync(sellerId, auctionId, Jpeg);

        Assert.True(result.IsSuccess);
        var auction = await factory.GetAuctionDtoInNewScopeAsync(auctionId);
        var image = Assert.Single(auction.Images);
        Assert.Equal(result.Value!.Url, image.Url);
        Assert.EndsWith(".jpg", image.Url);
    }

    [Fact]
    public async Task AddImage_ValidJpeg_IsServedUnderUrl()
    {
        var sellerId = await factory.CreateUserAsync("imageSeller2");
        var auctionId = await factory.CreateAuctionAsync(sellerId);
        var added = await factory.AddImageInNewScopeAsync(sellerId, auctionId, Jpeg);
        Assert.True(added.IsSuccess);

        var response = await factory.CreateClient().GetAsync(added.Value!.Url);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(Jpeg, await response.Content.ReadAsByteArrayAsync());
    }

    [Fact]
    public async Task RemoveImage_ExistingImage_DetesRowAndFile()
    {
        var sellerId = await factory.CreateUserAsync("imageSeller3");
        var auctionId = await factory.CreateAuctionAsync(sellerId);
        var added = await factory.AddImageInNewScopeAsync(sellerId, auctionId, Jpeg);
        Assert.True(added.IsSuccess);
        var image = added.Value!;

        var result = await factory.RemoveImageInNewScopeAsync(sellerId, auctionId, image.Id);

        Assert.True(result.IsSuccess);
        var auction = await factory.GetAuctionDtoInNewScopeAsync(auctionId);
        Assert.Empty(auction.Images);
        var response = await factory.CreateClient().GetAsync(image.Url);
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}