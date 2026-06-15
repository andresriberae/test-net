namespace FarmacorpPOS.Domain.Entities;

public class Barcode
{
    public Guid Id { get; set; }

    public string UniqueCodigo { get; set; } = string.Empty;

    public Guid ProductId { get; set; }

    public Product Product { get; set; } = null!;
}