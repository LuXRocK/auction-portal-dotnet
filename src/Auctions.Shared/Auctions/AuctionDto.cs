namespace Auctions.Shared.Auctions;

public record AuctionDto(
    int Id,
    string Title,
    string Description,
    decimal StartingPrice,
    decimal CurrentPrice,
    DateTimeOffset StartsAt,
    DateTimeOffset EndsAt,
    string Status,
    IReadOnlyList<AuctionImageDto> Images);
