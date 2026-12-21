using Auctions.Shared.Auctions;
using Auctions.Shared.Common;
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
}