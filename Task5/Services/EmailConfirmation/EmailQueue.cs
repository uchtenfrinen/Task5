using System.Threading.Channels;

namespace Task5.Services.EmailConfirmation;

public class EmailQueue
{
    private readonly Channel<EmailMessage> channel = Channel.CreateUnbounded<EmailMessage>();

    public void Enqueue(EmailMessage message)
    {
        bool written = channel.Writer.TryWrite(message);
        if (!written)
        {
            throw new InvalidOperationException("Queue is empty");
        }
    }

    public IAsyncEnumerable<EmailMessage> DequeueAsync(CancellationToken cancellationToken = default)
    {
        return channel.Reader.ReadAllAsync(cancellationToken);
    }
}