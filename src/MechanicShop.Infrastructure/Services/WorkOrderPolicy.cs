
using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Domain.Common.Results;
using MechanicShop.Domain.WorkOerders.Enums;
using MechanicShop.Infrastructure.Settings;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace MechanicShop.Infrastructure.Services
{
    public class WorkOrderPolicy(IAppDbContext context , IOptions<AppSettings>options) : IWorkOrderPolicy
    {
        public async Task<Result<Success>> CheckSpotAvailabilityAsync(Spot spot, DateTimeOffset startAt, DateTimeOffset endat, Guid? excludeWorkOrderId = null, CancellationToken ct = default)
        {
            var isOccupied = await context.WorkOrders.AnyAsync(wo =>
           wo.Spot == spot &&
           wo.StartAtUtc <endat &&
           wo.EndAtUtc >startAt&&
           (!excludeWorkOrderId.HasValue || wo.Id != excludeWorkOrderId));

            return isOccupied
              ? Error.Conflict("MechanicShop_Spot_Full", "The selected time slot is unavailable for the requested services.")
              : Result.success;

        }

        public async Task<bool> IsLaborOccupied(Guid laborId, Guid excludedWorkOrderId, DateTimeOffset startAt, DateTimeOffset endAt)
        {
            return await context.WorkOrders.AnyAsync(a =>
                a.LaborId == laborId &&
                a.Id != excludedWorkOrderId &&
                a.StartAtUtc < endAt &&
                a.EndAtUtc > startAt);
        }

        public bool IsOutsideOperatingHours(DateTimeOffset startAt, TimeSpan duration)
        {
            var opening = startAt.Date.Add(options.Value.OpeningTime.ToTimeSpan());
            var closing = startAt.Date.Add(options.Value.ClosingTime.ToTimeSpan());
            var endAt = startAt + duration;

            return startAt < opening || endAt > closing;
        }

        public async Task<bool> IsVehicleAlreadyScheduled(Guid vehicleId, DateTimeOffset startAt, DateTimeOffset endAt, Guid? excludedWorkOrderId = null)
        {
            return await context.WorkOrders.AnyAsync(a =>
        a.VehicleId == vehicleId &&
        (!excludedWorkOrderId.HasValue || a.Id != excludedWorkOrderId.Value) &&
        a.StartAtUtc < endAt &&
        a.EndAtUtc > startAt);
        }

        public Result<Success> ValidateMinimumRequirement(DateTimeOffset StartAt, DateTimeOffset EndAt)
        {
          if((EndAt - StartAt) < TimeSpan.FromMinutes(options.Value.MinimumAppointmentDurationInMinutes))
            {

                return Error.Conflict(
                    "WorkOrder_TooShort",
                    $"WorkOrder duration must be at least {options.Value.MinimumAppointmentDurationInMinutes} minutes.");
            }

          return Result.success;    

        }
    }
}
