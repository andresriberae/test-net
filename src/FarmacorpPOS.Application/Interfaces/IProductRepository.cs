using FarmacorpPOS.Domain.Entities;

namespace FarmacorpPOS.Application.Interfaces;

public interface IProductRepository : IRepository<Product>
{
    Task<Product?> GetByUniqueCodeAsync(string uniqueCode);
}