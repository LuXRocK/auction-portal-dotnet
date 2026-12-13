namespace Auctions.Api.Domain;

public class Bid
{
    public int Id { get; set; }
    public int AuctionId { get; set; }
    public string BidderId { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTimeOffset PlacedAt  { get; set; }
}