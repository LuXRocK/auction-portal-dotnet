using System.ComponentModel.DataAnnotations;

namespace Auctions.Shared.Auctions;

public record CreateAuctionRequest
{
    [Required]
    [StringLength(200, MinimumLength = 3)]
    public string Title { get; init; } = string.Empty;

    [Required]
    [StringLength(4000)]
    public string Description { get; init; } = string.Empty;

    [Range(typeof(decimal), "0.01", "9999999999.99", ParseLimitsInInvariantCulture = true)]
    public decimal StartingPrice { get; init; }

    [Range(1, int.MaxValue)]
    public int DurationDays { get; init; }
}