using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using FarmacorpPOS.Domain.Entities;

namespace FarmacorpPOS.Persistence.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(x => x.UniqueCodigo)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(x => x.UniqueCodigo)
            .IsUnique();

        builder.Property(x => x.Cost)
            .HasColumnType("decimal(18,2)");

        builder.Property(x => x.Price)
            .HasColumnType("decimal(18,2)");
    }
}