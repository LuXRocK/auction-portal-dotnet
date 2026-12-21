using Auctions.Shared.Auctions;
using Auctions.Shared.Common;
using System.Net;
using System.Net.Http.Json;

namespace Auctions.Web.Services;

public class AuctionsClient(HttpClient http)
{
    public async Task<PagedResult<AuctionDto>> GetAuctionsAsync(AuctionQuery query, CancellationToken cancellationToken = default)
    {
        var url = $"api/auctions?page={query.Page}&pageSize={query.PageSize}";
        if (!string.IsNullOrWhiteSpace(query.Search)) url += $"&search={Uri.EscapeDataString(query.Search)}";
        if (!string.IsNullOrWhiteSpace(query.Status)) url += $"&status={Uri.EscapeDataString(query.Status)}";

        var result = await http.GetFromJsonAsync<PagedResult<AuctionDto>>(url, cancellationToken);
        return result!;
    }

    public string GetImageUrl(AuctionImageDto image) => new Uri(http.BaseAddress!, image.Url).ToString();

    public async Task<AuctionDto?> GetAuctionAsync(int id, CancellationToken cancellationToken = default)
    {
        var response = await http.GetAsync($"api/auctions/{id}", cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound) return null;
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<AuctionDto>(cancellationToken);
    }
}