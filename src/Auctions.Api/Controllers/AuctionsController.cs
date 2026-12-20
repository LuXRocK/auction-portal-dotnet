using Auctions.Api.Services;
using Auctions.Shared.Auctions;
using Auctions.Shared.Bids;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Auctions.Api.Controllers;

[ApiController]
[Route("api/auctions")]
public class AuctionsController(
    AuctionService service,
    AuctionImageService imageService) : ControllerBase
{
    private string GetUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new InvalidOperationException("Missing user name claim (ClaimTypes.NameIdentifier).");
    }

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
    [Authorize]
    public async Task<IActionResult> Create(CreateAuctionRequest request, CancellationToken cancellationToken)
    {
        var result = await service.CreateAsync(GetUserId(), request, cancellationToken);
        return this.ToHttp(result, dto => CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto));
    }

    [HttpPut("{id:int}")]
    [Authorize]
    public async Task<IActionResult> Update(int id, UpdateAuctionRequest request, CancellationToken cancellationToken)
    {
        var result = await service.UpdateAsync(GetUserId(), id, request, cancellationToken);
        return this.ToHttp(result);
    }

    [HttpPost("{id:int}/bids")]
    [Authorize]
    public async Task<IActionResult> PlaceBid(int id, PlaceBidRequest request, CancellationToken cancellationToken)
    {
        var result = await service.PlaceBidAsync(GetUserId(), id, request, cancellationToken);
        return this.ToHttp(result, dto => StatusCode(StatusCodes.Status201Created, dto));
    }

    [HttpPost("{id:int}/images")]
    [Authorize]
    public async Task<IActionResult> AddImage(int id, IFormFile file, CancellationToken cancellationToken)
    {
        await using var content = file.OpenReadStream();
        var result = await imageService.AddAsync(GetUserId(), id, content, cancellationToken);
        return this.ToHttp(result, dto => StatusCode(StatusCodes.Status201Created, dto));
    }

    [HttpDelete("{id:int}/images/{imageId:int}")]
    [Authorize]
    public async Task<IActionResult> RemoveImage(int id, int imageId, CancellationToken cancellationToken)
    {
        var result = await imageService.RemoveAsync(GetUserId(), id, imageId, cancellationToken);
        return this.ToHttp(result, _ => StatusCode(StatusCodes.Status204NoContent));
    }
}