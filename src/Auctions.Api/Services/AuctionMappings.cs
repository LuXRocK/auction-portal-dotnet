using Auctions.Api.Domain;
using Auctions.Shared.Auctions;

namespace Auctions.Api.Services;

public static class AuctionMappings
{
    public static AuctionDto ToDto (this Auction auction) => new(
        auction.Id,
        auction.Title,
        auction.Description,
        auction.StartingPrice,
        auction.CurrentPrice,
        auction.StartsAt,
        auction.EndsAt,
        auction.Status.ToString(),
        auction.Images.OrderBy(i => i.Order).Select(i => i.ToDto()).ToList());
}

