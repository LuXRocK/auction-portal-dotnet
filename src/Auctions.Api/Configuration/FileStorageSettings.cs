namespace Auctions.Api.Configuration;

public class FileStorageSettings
{
    public const string SectionName = "FileStorage";
    public string RootPath { get; set; } = "uploads";
}
