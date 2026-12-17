using Auctions.Api.Data;
using Auctions.Shared.Notifications;
using Microsoft.EntityFrameworkCore;
using Auctions.Api.Domain;

namespace Auctions.Api.Services;

public class AuctionClosingService(
    AppDbContext db,
    TimeProvider timeProvider,
    IAuctionNotifier notifier,
    IEmailSender emailSender,
    ILogger<AuctionClosingService> logger)
{
    public async Task CloseEndedAuctionsAsync(CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var auctionsToCloseIds = await db.Auctions.Where(a => a.EndsAt <= now && a.Status == Domain.AuctionStatus.Active).Select(a => a.Id).ToListAsync(cancellationToken);
        foreach (var id in auctionsToCloseIds)
        {
            var auction = await db.Auctions.Include(a => a.Bids).FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
            if (auction is null) continue;
            try
            {
                if (!auction.Close(now).IsSuccess) continue;
                await db.SaveChangesAsync(cancellationToken);
                var message = new AuctionEndedMessage(
                    AuctionId: auction.Id,
                    FinalPrice: auction.CurrentPrice,
                    HasWinner: auction.WinnerId is not null);
                await notifier.AuctionEndedAsync(message, cancellationToken);
                await SendEmailAsync(auction, cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                db.ChangeTracker.Clear();
            }
        }
    }

    private async Task TrySendEmailAsync(string? recipient, string subject, string body, CancellationToken cancellationToken)
    {
        if (recipient is null) return;
        try
        {
            await emailSender.SendAsync(recipient, subject, body, cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "Failed to send email \"{Subject}\"", subject);
        }
    }

    private async Task SendEmailAsync(Auction auction, CancellationToken cancellationToken)
    {
        var sellerEmail = await db.Users
            .Where(u => u.Id == auction.SellerId)
            .Select(u => u.Email)
            .FirstOrDefaultAsync(cancellationToken);

        if (auction.WinnerId is null)
        {
            await TrySendEmailAsync(sellerEmail,
                subject: "Your auction ended without bids.",
                body: $"Your auction \"{auction.Title}\" has ended. Nobody placed a bid so you can list the item again.",
                cancellationToken);
        }
        else
        {
            var winnerEmail = await db.Users
                .Where(u => u.Id == auction.WinnerId)
                .Select(u => u.Email)
                .FirstOrDefaultAsync(cancellationToken);

            await TrySendEmailAsync(sellerEmail,
                subject: "Your auction has been won.",
                body: $"Your auction \"{auction.Title}\" has ended. Final price: {auction.CurrentPrice:0.00} PLN. You can contact the winner at {winnerEmail}.",
                cancellationToken);

            await TrySendEmailAsync(winnerEmail,
                subject: "You won the auction.",
                body: $"Congratulations! You won \"{auction.Title}\" for {auction.CurrentPrice:0.00} PLN. The seller will contact you by email.",
                cancellationToken);
        }
    }
}