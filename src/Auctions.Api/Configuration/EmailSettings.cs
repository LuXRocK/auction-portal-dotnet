namespace Auctions.Api.Configuration;

public class EmailSettings
{
    public const string SectionName = "Email";
    public string Host { get; set; } = string.Empty;
    public string? UserName { get; set; }
    public string? Password { get; set; }
    public string FromAddress { get; set; } = string.Empty;
    public int Port { get; set; }
}
