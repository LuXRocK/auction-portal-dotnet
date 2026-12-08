using Auctions.Api.Services;
using Auctions.Shared.Auctions;
using Microsoft.AspNetCore.Mvc;

namespace Auctions.Api.Controllers;

[ApiController]
[Route("api/auctions")]
public class AuctionsController(AuctionService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAuctions([FromQuery] AuctionQuery query, CancellationToken cancellationToken)
    {
        var result = await service.GetAuctionsAsync(query, cancellationToken);
        return this.ToHttp(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await service.GetByIdAsync(id, cancellationToken);
        return this.ToHttp(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateAuctionRequest request, CancellationToken cancellationToken)
    {
        var result = await service.CreateAsync(request, cancellationToken);
        return this.ToHttp(result, dto => CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateAuctionRequest request, CancellationToken cancellationToken)
    {
        var result = await service.UpdateAsync(id, request, cancellationToken);
        return this.ToHttp(result);
    }
}