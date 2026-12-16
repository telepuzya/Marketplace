using Marketplace.Api.Data;
using Marketplace.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Marketplace.Api.Jobs;

public sealed class ListingArchiveWorker(
    IServiceScopeFactory scopes,
    IConfiguration configuration,
    ILogger<ListingArchiveWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var interval = TimeSpan.FromMinutes(configuration.GetValue("Jobs:ArchiveIntervalMinutes", 60));
        using var timer = new PeriodicTimer(interval);

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                await ArchiveStaleListingsAsync(stoppingToken);
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                logger.LogError(exception, "Фонове архівування оголошень завершилось помилкою.");
            }
        }
    }

    private async Task ArchiveStaleListingsAsync(CancellationToken cancellationToken)
    {
        using var scope = scopes.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var days = configuration.GetValue("Jobs:ArchiveAfterDays", 90);
        var cutoff = DateTime.UtcNow.AddDays(-days);

        var archived = await db.Listings
            .Where(listing => listing.Status == ListingStatus.Published && listing.CreatedAt < cutoff)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(listing => listing.Status, ListingStatus.Archived),
                cancellationToken);

        if (archived > 0)
        {
            logger.LogInformation("Архівовано оголошень: {Count}", archived);
        }
    }
}
