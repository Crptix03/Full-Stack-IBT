using AddisEats.Api.Models.Notifications;

namespace AddisEats.Api.Services.NotificationService;

public class OrderConfirmationEmailService
{
    //private readonly IEmailSender _emailSender;
	private readonly IEmailQueue _queue;
    private readonly EmailTemplateRenderer _renderer;

	public OrderConfirmationEmailService(IEmailQueue queue, EmailTemplateRenderer renderer)
	{
		//_emailSender = emailSender;
		_queue = queue;
		_renderer = renderer;
	}
	public async Task<string> SendTestAsync(CancellationToken cancellationToken)
	{
		var customerName = "Almaz Bekele";
		decimal totalAmount = 530.50m;
		int orderId = 91;
		var placeOnUtc = DateTime.UtcNow;
		var timeZone = TimeZoneInfo.FindSystemTimeZoneById("Africa/Addis_Ababa");
		var localTime = TimeZoneInfo.ConvertTimeFromUtc(placeOnUtc, timeZone);

		var values = new Dictionary<string, string>
		{
			["CustomerName"] = customerName,
			["OrderReference"] = $"AE-{localTime:yyyyMMdd}-{orderId:D4}",
			["TotalAmount"] = $"{totalAmount:N2} ETB",
			["OrderTime"] = localTime.ToString("HH:mm, dd MMMM yyyy"),
		};
		//var htmlBody = await _renderer.RenderHtmlAsync("order-confirmed.en", values, cancellationToken);
		//var textBody = await _renderer.RenderTextAsync("order-confirmed.en", values, cancellationToken);

		var htmlTask = _renderer.RenderHtmlAsync("order-confirmed.en", values, cancellationToken);
		var textTask = _renderer.RenderTextAsync("order-confirmed.en", values, cancellationToken);

		await Task.WhenAll(htmlTask, textTask);
		var htmlBody = await htmlTask;
		var textBody = await textTask;

        var message = new EmailMessage("almaz@example.com", "Your Addis Eats Order Confirmation", htmlBody, textBody);

		var jobId = await _queue.EnqueueAsync(message, cancellationToken);

		return jobId;
	}
}