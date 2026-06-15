using FarmacorpPOS.Domain.Entities;

namespace FarmacorpPOS.Application.Interfaces;

public interface IBarcodeRepository : IRepository<Barcode>
{
    Task<Barcode?> GetByCodeAsync(string code);
}