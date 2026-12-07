using AddisEats.Api.Models.Notifications;

namespace AddisEats.Api.Services.NotificationService;

public interface IEmailSender
{
    Task<string> SendAsync(EmailMessage Message, CancellationToken cancellationToken);
}