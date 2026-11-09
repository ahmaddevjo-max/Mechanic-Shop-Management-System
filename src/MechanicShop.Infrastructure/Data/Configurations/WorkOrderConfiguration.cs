using MechanicShop.Domain.WorkOerders.Billing;
using MechanicShop.Domain.Workorders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MechanicShop.Infrastructure.Data.Configurations
{
    public class WorkOrderConfiguration : IEntityTypeConfiguration<WorkOrders>
    {
        public void Configure(EntityTypeBuilder<WorkOrders> builder)
        {
            builder.HasKey(wo => wo.Id).IsClustered(false);
            builder.Property(wo => wo.Id).ValueGeneratedNever();
            builder.Property(wo => wo.StartAtUtc).IsRequired();
            builder.Property(wo => wo.EndAtUtc).IsRequired();
            builder.Property(wo => wo.Spot).HasConversion<string>().IsRequired ();
            builder.Property(wo => wo.State).HasConversion<string>().IsRequired ();
            builder.Property(wo => wo.Discount).HasPrecision(18,2);
            builder.Property(wo => wo.Tax).HasPrecision(18,2);

            builder.Property(wo => wo.LaborId).IsRequired();
            builder.HasOne(wo => wo.Labor).WithMany().HasForeignKey(wo => wo.LaborId).IsRequired();
           
            builder.Property(wo => wo.VehicleId).IsRequired();
            builder.HasOne(wo => wo.Vehicle).WithMany().HasForeignKey(wo => wo.VehicleId).IsRequired();

            builder.HasOne(wo => wo.Invoice).WithOne(i => i.WorkOrder).HasForeignKey<Invoice>( i=> i.WorkOrderId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(wo => wo.RepairTasks).WithMany()
                .UsingEntity(j => j.ToTable("WorkOrderRepairTasks"));


            builder.Ignore(wo => wo.TotalPartsCost);
            builder.Ignore(wo => wo.Total);
            builder.Ignore(wo => wo.TotalLaborCost);


            builder.HasIndex(w => w.LaborId);
            builder.HasIndex(w => w.VehicleId);
            builder.HasIndex(w => w.State);
            builder.HasIndex(a => new { a.StartAtUtc, a.EndAtUtc });

        }
    }
}
