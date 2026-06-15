using Microsoft.EntityFrameworkCore;
using FarmacorpPOS.Application.Interfaces;
using FarmacorpPOS.Domain.Entities;
using FarmacorpPOS.Persistence.Context;

namespace FarmacorpPOS.Infrastructure.Repositories;

public class ProductRepository : Repository<Product>, IProductRepository
{
    public ProductRepository(AppDbContext context)
        : base(context)
    {
    }

    public async Task<Product?> GetByUniqueCodeAsync(string uniqueCode)
    {
        return await _context.Products
            .Include(p => p.ProductCategories)
            .ThenInclude(pc => pc.Category)
            .FirstOrDefaultAsync(p => p.UniqueCodigo == uniqueCode);
    }

    public override async Task<IEnumerable<Product>> GetAllAsync()
    {
        return await _context.Products
            .Include(p => p.ProductCategories)
            .ThenInclude(pc => pc.Category)
            .ToListAsync();
    }
}