using Auctions.Api.Data;
using Auctions.Api.Domain;
using Auctions.Api.Services;
using Auctions.Shared.Auctions;
using Auctions.Shared.Bids;
using Docker.DotNet.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.PostgreSql;
using Microsoft.AspNetCore.TestHost;
using Auctions.Api.BackgroundJobs;

namespace Auctions.Tests.Integration;

public class AuctionsApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _db = new PostgreSqlBuilder("postgres:18").Build();

    public FakeEmailSender EmailSender { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:Default", _db.GetConnectionString());
        builder.UseEnvironment("Testing");
        builder.ConfigureTestServices(services =>
        {
            services.AddSingleton<IEmailSender>(EmailSender);

            var worker = services.Single(d => d.ImplementationType == typeof(AuctionClosingWorker));
            services.Remove(worker);
        });
        builder.UseSetting("FileStorage:RootPath", Path.Combine(Path.GetTempPath(), "auction-tests-uploads"));
            
    }

    public async Task InitializeAsync()
    {
        await _db.StartAsync();
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.MigrateAsync();
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        await base.DisposeAsync();
        await _db.DisposeAsync();
    }
    public async Task<Result<BidDto>> PlaceBidInNewScopeAsync(string bidderId, int auctionId, decimal amount)
    {
        using var scope = Services.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<AuctionService>();
        return await service.PlaceBidAsync(bidderId, auctionId, new PlaceBidRequest { Amount = amount }, CancellationToken.None);
    }

    public async Task<Result<AuctionImageDto>> AddImageInNewScopeAsync(string userId, int auctionId, byte[] content)
    {
        using var scope = Services.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<AuctionImageService>();
        return await service.AddAsync(userId, auctionId, new MemoryStream(content), CancellationToken.None);
    }

    public async Task<AuctionDto> GetAuctionDtoInNewScopeAsync(int auctionId)
    {
        using var scope = Services.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<AuctionService>();
        var result = await service.GetByIdAsync(auctionId, CancellationToken.None);
        Assert.True(result.IsSuccess);
        return result.Value!;
    }

    public async Task<Result<AuctionImageDto>> RemoveImageInNewScopeAsync(string userId, int auctionId, int imageId)
    {
        using var scope = Services.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<AuctionImageService>();
        return await service.RemoveAsync(userId, auctionId, imageId, CancellationToken.None);
    }

    public async Task<string> CreateUserAsync(string name)
    {
        using var scope = Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var user = new ApplicationUser { UserName = $"{name}@test.pl", Email = $"{name}@test.pl" };
        var result = await userManager.CreateAsync(user);
        Assert.True(result.Succeeded);
        return user.Id;
    }

    public async Task<int> CreateAuctionAsync(string sellerId)
    {
        using var scope = Services.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<AuctionService>();
        var request = new CreateAuctionRequest
        {
            Title = "Gitara",
            Description = "Gitara akustyczna",
            StartingPrice = 100m,
            DurationDays = 7
        };
        var result = await service.CreateAsync(sellerId, request, CancellationToken.None);
        Assert.True(result.IsSuccess);
        return result.Value!.Id;
    }

    public async Task EndAuctionAsync(int auctionId)
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Auctions
            .Where(a => a.Id == auctionId)
            .ExecuteUpdateAsync(s => s.SetProperty(a => a.EndsAt,
            DateTimeOffset.UtcNow.AddMinutes(-1)));
    }

    public async Task CloseEndedAuctionsInNewScopeAsync()
    {
        using var scope = Services.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<AuctionClosingService>();
        await service.CloseEndedAuctionsAsync(CancellationToken.None);
    }
    public async Task<Auction> GetAuctionAsync(int auctionId)
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        return await db.Auctions.SingleAsync(a => a.Id == auctionId);
    }
}