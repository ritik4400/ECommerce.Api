using ECommerce.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Api.src.Configurations;

// ProductConfiguration.cs
public class ProductConfiguration : BaseEntityConfiguration<Product>
{
    public override void Configure(EntityTypeBuilder<Product> b)
    {
        base.Configure(b);
        b.Property(x => x.Name).HasMaxLength(200).IsRequired();
        b.Property(x => x.Slug).HasMaxLength(220).IsRequired();
        b.Property(x => x.Sku).HasMaxLength(50).IsRequired();
        b.Property(x => x.Description).HasMaxLength(4000);
        b.Property(x => x.Price).HasPrecision(18, 2);
        b.Property(x => x.Version).IsRowVersion();   // uses PostgreSQL's xmin

        b.HasIndex(x => x.Slug).IsUnique();
        b.HasIndex(x => x.Sku).IsUnique();
        b.HasIndex(x => x.Price);
        b.HasIndex(x => x.CreatedAt);

        b.ToTable(t =>
        {
            t.HasCheckConstraint("CK_Products_Price", "\"Price\" >= 0");
            t.HasCheckConstraint("CK_Products_Stock", "\"StockQuantity\" >= 0");
        });

        b.HasOne(x => x.Category).WithMany(c => c.Products)
            .HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Restrict);

        b.HasIndex(x => x.Name).HasMethod("gin").HasOperators("gin_trgm_ops");
            b.HasIndex(x => x.Description).HasMethod("gin").HasOperators("gin_trgm_ops");
    }
}