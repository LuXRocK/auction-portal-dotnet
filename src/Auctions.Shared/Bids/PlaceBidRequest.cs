using System.ComponentModel.DataAnnotations;

namespace Auctions.Shared.Bids;

public record PlaceBidRequest
{
    [Range(typeof(decimal), "0.01", "9999999999.99", ParseLimitsInInvariantCulture = true)]
    public decimal Amount { get; init; }
}
