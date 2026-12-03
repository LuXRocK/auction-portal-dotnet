using System.ComponentModel.DataAnnotations;

namespace Auctions.Shared.Auctions;

public record AuctionQuery
{
    public string? Search {  get; init; }
    public string? Status { get; init; }

    [Range(1, int.MaxValue)]
    public int Page { get; init; } = 1;

    [Range(1, 100)]
    public int PageSize { get; init; } = 20;
}