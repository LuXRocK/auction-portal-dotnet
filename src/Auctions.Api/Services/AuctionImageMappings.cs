using Auctions.Shared.Auctions;
using Auctions.Api.Domain;

namespace Auctions.Api.Services;

public static class AuctionImageMappings
{
    public static AuctionImageDto ToDto(this AuctionImage image) => new(
        image.Id,
        $"/uploads/auctions/{image.AuctionId}/{image.FileName}",
        image.Order);
}