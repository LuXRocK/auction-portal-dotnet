namespace Auctions.Api.Services;

public static class ImageTypeDetector
{
    public const int HeaderLength = 12;

    private static readonly byte[] JpegSignature = [0xFF, 0xD8, 0xFF];
    private static readonly byte[] PngSignature = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];
    private static readonly byte[] RiffSignature = [0x52, 0x49, 0x46, 0x46];
    private static readonly byte[] WebPSignature = [0x57, 0x45, 0x42, 0x50];

    public static string? DetectExtension(ReadOnlySpan<byte> header)
    {
        if (header.StartsWith(JpegSignature)) return ".jpg";
        if (header.StartsWith(PngSignature)) return ".png";
        if (header.StartsWith(RiffSignature))
        {
            if (header.Length >= HeaderLength)
            {
                if (header.Slice(8).StartsWith(WebPSignature)) return ".webp";
            }
        }
        return null;
    }

}