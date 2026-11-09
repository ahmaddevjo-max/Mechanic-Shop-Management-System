

using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;

namespace MechanicShop.Infrastructure.Data.Interceptors
{
    public class AuditableEntityInterceptor(IUser user , TimeProvider dateTime) 
        : SaveChangesInterceptor
    {

        public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
        {

            return base.SavingChanges(eventData, result);
        }

        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {

            return base.SavingChangesAsync(eventData, result, cancellationToken);
        }

        public void UpdateEntities(DbContext? context)
        {
            if(context is null)
            {
                return;
            }

            foreach (var entry in context.ChangeTracker.Entries<AuditableEntity>())
            {
                if (entry.State is EntityState.Added or EntityState.Modified || entry.HasChangedOwnedEntities())
                {

                    var utcNow = dateTime.GetUtcNow();

                    if (entry.State == EntityState.Added)
                    {
                        entry.Entity.CreatedBy = user.Id;
                        entry.Entity.CreatedAtUtc = utcNow;
                    }


                    entry.Entity.LastModifidBy = user.Id;
                    entry.Entity.LastModifidUtc = utcNow;


                    foreach (var ownedEntry in entry.References)
                    {
                        if (ownedEntry.TargetEntry is { Entity: AuditableEntity ownedEntity } && ownedEntry.TargetEntry.State is EntityState.Added or EntityState.Modified)
                        {
                            if (ownedEntry.TargetEntry.State == EntityState.Added)
                            {
                                ownedEntity.CreatedBy = user.Id;
                                ownedEntity.CreatedAtUtc = utcNow;
                            }

                                ownedEntity.LastModifidBy  = user.Id;
                                ownedEntity.LastModifidUtc = utcNow;
                        }
                    }


                }
            }


        } 
    }

    public static class Extensions
    {
        public static bool HasChangedOwnedEntities(this EntityEntry entry) =>
            entry.References.Any(r =>
                r.TargetEntry?.Metadata.IsOwned() == true &&
                (r.TargetEntry.State == EntityState.Added ||
                 r.TargetEntry.State == EntityState.Modified));
    } 
}
