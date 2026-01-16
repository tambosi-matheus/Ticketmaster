namespace Infrastructure.Adapters;

using Domain.Ports;

public class ConsoleEmailAdapter : IEmailService
{
    public async Task SendEmailAsync(string recipientEmail, byte[] attachment, string fileName)
    {
        Console.WriteLine($"[EMAIL ADAPTER] Sending file {fileName} to {recipientEmail}...");
        await Task.CompletedTask;
    }
}