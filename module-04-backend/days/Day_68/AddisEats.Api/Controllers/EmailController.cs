using AddisEats.Api.Services.NotificationService;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class EmailController : ControllerBase
{
    private readonly OrderConfirmationEmailService _emailService;

    public EmailController(OrderConfirmationEmailService emailService)
    {
        _emailService = emailService;
    }

    [HttpPost("order-confirmation")]
    public async Task<IActionResult> SendTestEmail(CancellationToken cancellationToken)
    {
        var jobId = await _emailService.SendTestAsync(cancellationToken);

        return Accepted(new { JobId = jobId, Status = "Queued", Message = "Order confirmation email has been queued" });
    } 
}