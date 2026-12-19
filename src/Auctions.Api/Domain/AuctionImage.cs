namespace Auctions.Api.Domain;

public class AuctionImage
{
    public int Id { get; set; }
    public int AuctionId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public int Order {  get; set; }
}
