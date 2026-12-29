using Task5.Services.EmailConfirmation;

namespace Task5.Services;

public class EmailBackgroundService : BackgroundService
{
    private readonly EmailQueue emailQueue;
    private readonly EmailService emailService;
    private readonly ILogger<EmailBackgroundService> logger;

    public EmailBackgroundService(
        EmailQueue emailQueue,
        EmailService emailService,
        ILogger<EmailBackgroundService> logger)
    {
        this.emailQueue = emailQueue;
        this.emailService = emailService;
        this.logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        await foreach (var emailJob in emailQueue.DequeueAsync(cancellationToken))
        {
            try
            {
                await emailService.SendAsync(
                    emailJob.ToEmail,
                    emailJob.Subject,
                    emailJob.HtmlBody,
                    emailJob.TextBody,
                    cancellationToken);
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Email to {To} failed", emailJob.ToEmail);
            }
        }
    }
}