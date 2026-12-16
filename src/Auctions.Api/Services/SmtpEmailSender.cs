using Auctions.Api.Configuration;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Options;
using MimeKit;
using MailKit;

namespace Auctions.Api.Services;

public class SmtpEmailSender(IOptions<EmailSettings> settings) : IEmailSender
{
    public async Task SendAsync(string recipient, string subject, string body, CancellationToken cancellationToken)
    {
        var email = settings.Value;

        var message = new MimeMessage();
        message.From.Add(MailboxAddress.Parse(email.FromAddress));
        message.To.Add(MailboxAddress.Parse(recipient));
        message.Subject = subject;
        message.Body = new TextPart("plain") { Text = body };

        using var client = new SmtpClient();
        await client.ConnectAsync(email.Host, email.Port, cancellationToken: cancellationToken);

        if (email.UserName != null && email.Password != null) await client.AuthenticateAsync(email.UserName, email.Password, cancellationToken);

        await client.SendAsync(message, cancellationToken);
        await client.DisconnectAsync(true, cancellationToken);
    }
}