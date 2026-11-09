
using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Domain.WorkOerders.Enums;
using MechanicShop.Infrastructure.Settings;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace MechanicShop.Infrastructure.BackgroundJobs
{
    public class OverdueBookingCleanupService(
    IServiceScopeFactory scopeFactory,
    ILogger<OverdueBookingCleanupService> logger,
    IOptions<AppSettings> appSettings,
    TimeProvider dateTime) : BackgroundService
    {
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            
            using var timer = new PeriodicTimer(TimeSpan.FromMinutes(appSettings.Value.OverdueBookingCleanupFrequencyMinutes));
         
            
            while(await timer.WaitForNextTickAsync(stoppingToken))
            {
                logger.LogInformation("Checking overdue work orders at {Now}", dateTime.GetUtcNow());
             
                try
                {
                    var scop = scopeFactory.CreateScope();
                    var db = scop.ServiceProvider.GetRequiredService<IAppDbContext>();
                   
                    var cutoff = dateTime.GetUtcNow().AddMinutes(appSettings.Value.BookingCancellationThresholdMinutes);
                   
                    var overdue = db.WorkOrders
                        .Where(wo => wo.State == WorkOrderState.Scheduled && wo.StartAtUtc <= cutoff).ToList();

                    if (overdue.Count > 0)
                    {
                        foreach (var wo in overdue)
                        {
                            var result = wo.Cancel();

                            if (result.IsError)
                            {
                                logger.LogWarning("Failed to cancel WorkOrder {Id}: {Error}", wo.Id, result.Errors);
                            }
                        }

                        await db.SaveChangesAsync(stoppingToken);

                        logger.LogInformation("Cancelled {Count} overdue work orders: {Ids}", overdue.Count, overdue.Select(w => w.Id));
                    }
                    else
                    {
                        logger.LogInformation("No overdue work orders found.");
                    }
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Error cleaning up overdue work orders.");
                }
            }
        }
    }
}
