using CodeDeParfum.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace CodeDeParfum.Infrastructure.Services;

public class EmailService : IEmailService
{
    private readonly ILogger<EmailService> _logger;

    public EmailService(ILogger<EmailService> logger)
    {
        _logger = logger;
    }

    public Task SendEmailAsync(string to, string subject, string body)
    {



        
        _logger.LogInformation("=========================================");
        _logger.LogInformation($"[EMAIL POSLAT]");
        _logger.LogInformation($"Za: {to}");
        _logger.LogInformation($"Naslov: {subject}");
        _logger.LogInformation($"Poruka:\n{body}");
        _logger.LogInformation("=========================================");

        return Task.CompletedTask;
    }
}
