using ECommerce.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Api.src.Configurations;

// OrderStatusHistoryConfiguration.cs
public class OrderStatusHistoryConfiguration : BaseEntityConfiguration<OrderStatusHistory>
{
    public override void Configure(EntityTypeBuilder<OrderStatusHistory> b)
    {
        base.Configure(b);
        b.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.Note).HasMaxLength(500);
        b.HasOne(x => x.Order).WithMany(o => o.StatusHistory)
            .HasForeignKey(x => x.OrderId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.ChangedByUser).WithMany()
            .HasForeignKey(x => x.ChangedByUserId).OnDelete(DeleteBehavior.Restrict);
    }
}