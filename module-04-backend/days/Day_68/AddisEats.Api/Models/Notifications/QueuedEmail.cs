namespace AddisEats.Api.Models.Notifications;

public record QueuedEmail
(
	string Id,
	EmailMessage Message
);