using MechanicShop.Domain.WorkOerders.Billing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MechanicShop.Infrastructure.Data.Configurations
{
    public class InvoiceConfiguration : IEntityTypeConfiguration<Invoice>
    {
        public void Configure(EntityTypeBuilder<Invoice> builder)
        {
            builder.HasKey(v => v.Id).IsClustered(false);
            builder.Property(v =>v.Id).ValueGeneratedNever();
            builder.Property(v => v.IssuedAtUtc).IsRequired();
            builder.Property(v => v.DiscountAmount).HasPrecision(18,2).IsRequired();
            builder.Property(v => v.TaxAmount).HasPrecision(18, 2).IsRequired();
            builder.Property(v => v.PaidAt);
            builder.Property(v => v.Status).HasConversion<string>().IsRequired();
            builder.Navigation(v => v.LineItems).UsePropertyAccessMode(PropertyAccessMode.Field);

            builder.OwnsMany(v => v.LineItems, Items =>
            {
                Items.ToTable("InvoiceLineItems");
                Items.WithOwner().HasForeignKey(i => i.InvoiceId);
                Items.HasKey(i => new { i.InvoiceId, i.LineNumber });
                Items.Property(i => i.LineNumber).ValueGeneratedNever();
                Items.Property(i => i.Description).HasMaxLength(200).IsRequired();
                Items.Property(i => i.Quantity).IsRequired();
                Items.Property(i => i.UnitPrice).HasPrecision(18,2).IsRequired();
                
            });
        }
    }
}
