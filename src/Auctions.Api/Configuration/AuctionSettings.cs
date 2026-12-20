namespace Auctions.Api.Configuration;

public class AuctionSettings
{
    public const string SectionName = "Auctions";
    public int MinDurationDays { get; set; } = 1;
    public int MaxDurationDays { get; set; } = 30;
    public decimal MinIncrement { get; set; } = 5;
    public int MaxBidAttempts { get; set; } = 3;
    public int ClosingIntervalSeconds { get; set; } = 15;
    public int MaxImages { get; set; } = 10;
    public int MaxImageSizeBytes { get; set; } = 5242880;
}
