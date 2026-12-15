using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace AddisEats.Api.Services.NotificationService;

public class EmailBackgroundWorker : BackgroundService
{
    private readonly IEmailQueue _queue;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<EmailBackgroundWorker> _logger;

    public EmailBackgroundWorker(IEmailQueue queue, IServiceScopeFactory scopeFactory, ILogger<EmailBackgroundWorker> logger)
    {
        _queue = queue;
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var job in _queue.ReadAllAsync(stoppingToken))
        {
            try
            {
                _logger.LogInformation("Email job {jobId} received at {Time}. Waiting 2 minutes....", job.Id, DateTime.Now);
                await Task.Delay(TimeSpan.FromMinutes(2), stoppingToken);
                _logger.LogInformation("Processing email job {JobId} at {Time}", job.Id, DateTime.Now);

                using var scope = _scopeFactory.CreateScope();

                var emailSender = scope.ServiceProvider.GetRequiredService<IEmailSender>();
                var fileName = await emailSender.SendAsync(job.Message, stoppingToken);

                _logger.LogInformation("Email job {JobId} completed. File: {FileName}", job.Id, fileName);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;  
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Email job {JobId} failed", job.Id);
            }
        }
    }
}
        