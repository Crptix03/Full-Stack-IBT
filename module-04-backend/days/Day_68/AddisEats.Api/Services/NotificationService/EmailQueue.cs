using System.Threading.Channels;
using AddisEats.Api.Models.Notifications;

namespace AddisEats.Api.Services.NotificationService;

public class EmailQueue : IEmailQueue
{
    private readonly Channel<QueuedEmail> _channel;

    public EmailQueue()
    {
        _channel = Channel.CreateBounded<QueuedEmail> 
            (new BoundedChannelOptions(100) 
            { 
                FullMode = BoundedChannelFullMode.Wait, 
                SingleReader = true, 
                SingleWriter = false 
            });
    }

    public async Task<string> EnqueueAsync(EmailMessage message, CancellationToken cancellationToken)
    {
        var job = new QueuedEmail(Guid.NewGuid().ToString("N"), message);
        await _channel.Writer.WriteAsync(job, cancellationToken);
        return job.Id;
    }

    public IAsyncEnumerable<QueuedEmail> ReadAllAsync(CancellationToken cancellationToken)
    {
        return _channel.Reader.ReadAllAsync(cancellationToken);
    }
}