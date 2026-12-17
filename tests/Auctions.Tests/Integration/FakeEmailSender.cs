using Auctions.Api.Services;

namespace Auctions.Tests.Integration;

public record SentEmail(string Recipient, string Subject, string Body);

public class FakeEmailSender : IEmailSender
{
    public List<SentEmail> Sent { get; } = [];
    public bool ShouldFail { get; set; }

    public Task SendAsync(string recipient, string subject, string body, CancellationToken cancellationToken)
    {
        if (ShouldFail) throw new InvalidOperationException("Mail server is down.");
        var email = new SentEmail(
            Recipient: recipient,
            Subject: subject,
            Body: body);
        Sent.Add(email);
        return Task.CompletedTask;
    }
}