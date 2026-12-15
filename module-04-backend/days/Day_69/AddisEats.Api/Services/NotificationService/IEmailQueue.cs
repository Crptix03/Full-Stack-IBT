using AddisEats.Api.Models.Notifications;

namespace AddisEats.Api.Services.NotificationService;

public interface IEmailQueue
{
	Task<string> EnqueueAsync(EmailMessage message, CancellationToken cancellationToken);
	IAsyncEnumerable<QueuedEmail> ReadAllAsync(CancellationToken cancellationToken);
}