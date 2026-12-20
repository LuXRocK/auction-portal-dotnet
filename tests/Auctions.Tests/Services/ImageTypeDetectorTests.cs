using Auctions.Api.Services;

namespace Auctions.Tests.Services;

public class ImageTypeDetectorTests
{
    [Theory]
    [InlineData(new byte[] { 0xFF, 0xD8, 0xFF, 0xE0 }, ".jpg")]
    [InlineData(new byte[] { 0x52, 0x49, 0x46, 0x46, 1, 2, 3, 4, 0x57, 0x41, 0x56, 0x45 }, null)] //wav
    [InlineData(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }, ".png")]
    [InlineData(new byte[] { 0x52, 0x49, 0x46, 0x46, 1, 2, 3, 4, 0x57, 0x45, 0x42, 0x50 }, ".webp")]
    [InlineData(new byte[] { 0x52, 0x49, 0x46, 0x46 }, null)] // RIFF only
    [InlineData(new byte[] { 0x4D, 0x5A }, null)] // EXE
    [InlineData(new byte[] { }, null)] // empty file
    public void DetectExtension_Header_ReturnsExpectedExtension(byte[] header, string? expected)
    {
        var result = ImageTypeDetector.DetectExtension(header);

        Assert.Equal(expected, result);
    } 
}