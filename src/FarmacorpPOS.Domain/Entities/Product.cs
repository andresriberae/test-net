namespace FarmacorpPOS.Domain.Entities;

public class Product
{
    public Guid Id { get; set; }

    public string UniqueCodigo { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public decimal Cost { get; set; }

    public decimal Price { get; set; }

    public int Stock { get; set; }

    public ICollection<Barcode> Barcodes { get; set; } = new List<Barcode>();

    public ICollection<ProductCategory> ProductCategories { get; set; } = new List<ProductCategory>();
}