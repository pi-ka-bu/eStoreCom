using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Catalog.Domain.Entities;
using Catalog.Domain.ValueObjects;

namespace Catalog.Infrastructure.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");

        builder.HasKey(p => p.Id);

        builder.OwnsOne(p => p.Name, nameBuilder =>
        {
            nameBuilder.Property(n => n.Value)
                .HasColumnName("Name")
                .HasMaxLength(200)
                .IsRequired();
        });

        builder.OwnsOne(p => p.Price, priceBuilder =>
        {
            priceBuilder.Property(m => m.Amount)
                .HasColumnName("Price")
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            priceBuilder.Property(m => m.Currency)
                .HasColumnName("Currency")
                .HasMaxLength(3)
                .IsRequired()
                .HasDefaultValue("USD");
        });












		
		builder.Property(p=>p.Sku).HasConversion(
				sku => sku.Value,
				value => Sku.Create(value)!)
				.HasColumnName("Sku")
				.HasMaxLength(50)
				.IsRequired();

        builder.OwnsOne(p => p.Inventory, inventoryBuilder =>
        {
            inventoryBuilder.Property(i => i.Quantity)
                .HasColumnName("Quantity")
                .IsRequired()
                .HasDefaultValue(0);

            inventoryBuilder.Property(i => i.ReorderLevel)
                .HasColumnName("ReorderLevel")
                .IsRequired()
                .HasDefaultValue(0);

            inventoryBuilder.Ignore(i => i.IsInStock);
            inventoryBuilder.Ignore(i => i.NeedsReorder);
        });

        builder.Property(p => p.Description)
            .HasMaxLength(1000);

        builder.Property(p => p.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(p => p.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");

        builder.Property(p => p.UpdatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");

        builder.HasIndex(p => p.IsActive)
            .HasDatabaseName("IX_Products_IsActive");

        builder.HasIndex(p => p.CreatedAt)
            .HasDatabaseName("IX_Products_CreatedAt");



    }
}

