using ECommerce.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Api.src.Configurations;

// OrderConfiguration.cs
public class OrderConfiguration : BaseEntityConfiguration<Order>
{
    public override void Configure(EntityTypeBuilder<Order> b)
    {
        base.Configure(b);
        b.Property(x => x.OrderNumber).HasMaxLength(30).IsRequired();
        b.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.SubTotal).HasPrecision(18, 2);
        b.Property(x => x.ShippingFee).HasPrecision(18, 2);
        b.Property(x => x.TotalAmount).HasPrecision(18, 2);
        b.Property(x => x.Version).IsRowVersion();

        b.HasIndex(x => x.OrderNumber).IsUnique();
        b.HasIndex(x => new { x.UserId, x.CreatedAt });   // order history
        b.HasIndex(x => x.Status);

        b.OwnsOne(x => x.ShippingAddress, a =>
        {
            a.Property(p => p.FullName).HasMaxLength(100).IsRequired();
            a.Property(p => p.PhoneNumber).HasMaxLength(20).IsRequired();
            a.Property(p => p.Line1).HasMaxLength(200).IsRequired();
            a.Property(p => p.Line2).HasMaxLength(200);
            a.Property(p => p.City).HasMaxLength(100).IsRequired();
            a.Property(p => p.State).HasMaxLength(100).IsRequired();
            a.Property(p => p.PostalCode).HasMaxLength(12).IsRequired();
            a.Property(p => p.Country).HasMaxLength(100).IsRequired();
        });
        b.Navigation(x => x.ShippingAddress).IsRequired();

        b.HasOne(x => x.User).WithMany(u => u.Orders)
            .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
    }
}