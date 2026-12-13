using Auctions.Api.Domain;
using Auctions.Shared.Bids;

namespace Auctions.Api.Services;

public static class BidMappings
{
    public static BidDto ToDto(this Bid bid) => new(
        bid.Id,
        bid.AuctionId,
        bid.Amount,
        bid.PlacedAt);
}