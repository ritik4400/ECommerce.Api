using ECommerce.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Api.src.Configurations;

// ProductImageConfiguration.cs
public class ProductImageConfiguration : BaseEntityConfiguration<ProductImage>
{
    public override void Configure(EntityTypeBuilder<ProductImage> b)
    {
        base.Configure(b);
        b.Property(x => x.Url).HasMaxLength(1000).IsRequired();
        b.HasOne(x => x.Product).WithMany(p => p.Images)
            .HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Cascade);
    }
}