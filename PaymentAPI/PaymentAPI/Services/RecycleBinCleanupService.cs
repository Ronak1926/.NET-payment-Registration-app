using Microsoft.EntityFrameworkCore;
using PaymentAPI.Models;

namespace PaymentAPI.Services
{
    public class RecycleBinCleanupService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<RecycleBinCleanupService> _logger;

        private static readonly TimeSpan RunInterval = TimeSpan.FromHours(6);
        private const int RetentionDays = 30;

        public RecycleBinCleanupService(IServiceScopeFactory scopeFactory, ILogger<RecycleBinCleanupService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using var timer = new PeriodicTimer(RunInterval);

            // Run once on startup
            await CleanupAsync(stoppingToken);

            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                await CleanupAsync(stoppingToken);
            }
        }

        private async Task CleanupAsync(CancellationToken stoppingToken)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<PaymentDetailContext>();

                var cutoff = DateTime.UtcNow.AddDays(-RetentionDays);

                var oldDeleted = await db.PaymentDetails
                    .Where(x => x.IsDeleted && x.DeletedAtUtc != null && x.DeletedAtUtc <= cutoff)
                    .ToListAsync(stoppingToken);

                if (oldDeleted.Count == 0)
                {
                    return;
                }

                db.PaymentDetails.RemoveRange(oldDeleted);
                await db.SaveChangesAsync(stoppingToken);

                _logger.LogInformation("Recycle bin cleanup removed {Count} payment details older than {RetentionDays} days.", oldDeleted.Count, RetentionDays);
            }
            catch (OperationCanceledException)
            {
                // ignore
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Recycle bin cleanup failed.");
            }
        }
    }
}
