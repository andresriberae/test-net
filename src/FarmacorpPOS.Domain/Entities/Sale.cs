namespace FarmacorpPOS.Domain.Entities;

public class Sale
{
    public Guid Id { get; set; }

    public Guid ProductId { get; set; }

    public string ProductUniqueCodigo { get; set; } = string.Empty;

    public decimal FinalPrice { get; set; }

    public DateTime SaleDate { get; set; }

    public Product Product { get; set; } = null!;
}