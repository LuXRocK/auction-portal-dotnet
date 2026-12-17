using Auctions.Api.Configuration;
using Microsoft.Extensions.Options;
using Auctions.Api.Services;

namespace Auctions.Api.BackgroundJobs;

public class AuctionClosingWorker(
    IServiceScopeFactory scopeFactory,
    IOptions<AuctionSettings> settings,
    ILogger<AuctionClosingWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var interval = TimeSpan.FromSeconds(settings.Value.ClosingIntervalSeconds);
        using var timer = new PeriodicTimer(interval);

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                using var scope = scopeFactory.CreateScope();
                var service = scope.ServiceProvider.GetRequiredService<AuctionClosingService>();
                await service.CloseEndedAuctionsAsync(stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Closing ended auctions failed.");
            }
        }
    }
}