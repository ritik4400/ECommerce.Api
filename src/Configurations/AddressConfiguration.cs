using ECommerce.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Api.src.Configurations;

// AddressConfiguration.cs
public class AddressConfiguration : BaseEntityConfiguration<Address>
{
    public override void Configure(EntityTypeBuilder<Address> b)
    {
        base.Configure(b);
        b.Property(x => x.FullName).HasMaxLength(100).IsRequired();
        b.Property(x => x.PhoneNumber).HasMaxLength(20).IsRequired();
        b.Property(x => x.Line1).HasMaxLength(200).IsRequired();
        b.Property(x => x.Line2).HasMaxLength(200);
        b.Property(x => x.City).HasMaxLength(100).IsRequired();
        b.Property(x => x.State).HasMaxLength(100).IsRequired();
        b.Property(x => x.PostalCode).HasMaxLength(12).IsRequired();
        b.Property(x => x.Country).HasMaxLength(100).IsRequired();

        b.HasIndex(x => x.UserId, "IX_Addresses_UserId");
        b.HasIndex(x => x.UserId, "UX_Addresses_UserId_Default")
            .IsUnique().HasFilter("\"IsDefault\"");   // one default per user

        b.HasOne(x => x.User).WithMany(u => u.Addresses)
            .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
    }
}