using System.ComponentModel.DataAnnotations;

namespace Auctions.Api.Domain;

public class Auction
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description {  get; set; } = string.Empty;
    public decimal StartingPrice { get; set; }
    public decimal CurrentPrice { get; set; }
    public DateTimeOffset StartsAt { get; set; }
    public DateTimeOffset EndsAt { get; set; }
    public AuctionStatus Status { get; set; } = AuctionStatus.Active;

    // Concurrency token: mapped to PostgreSQL system column xmin
    [Timestamp]
    public uint Version { get; set; }
}

