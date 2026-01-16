namespace Domain.Ports;

using Domain.Entities;

public interface IEmailService
{
    Task SendEmailAsync(string recipientEmail, byte[] attachment, string fileName);
}

