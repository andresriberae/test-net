using FarmacorpPOS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FarmacorpPOS.Persistence.Configurations;

public class BarcodeConfiguration : IEntityTypeConfiguration<Barcode>
{
    public void Configure(EntityTypeBuilder<Barcode> builder)
    {
        builder.ToTable("Barcodes");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.UniqueCodigo)
            .IsRequired();

        builder.HasOne(x => x.Product)
            .WithMany(x => x.Barcodes)
            .HasForeignKey(x => x.ProductId);
    }
}