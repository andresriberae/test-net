using Microsoft.EntityFrameworkCore;
using FarmacorpPOS.Application.Interfaces;
using FarmacorpPOS.Domain.Entities;
using FarmacorpPOS.Persistence.Context;

namespace FarmacorpPOS.Infrastructure.Repositories;

public class BarcodeRepository : Repository<Barcode>, IBarcodeRepository
{
    public BarcodeRepository(AppDbContext context)
        : base(context)
    {
    }

    public async Task<Barcode?> GetByCodeAsync(string barcode)
    {
        return await _context.Barcodes
            .Include(b => b.Product)
            .FirstOrDefaultAsync(b => b.UniqueCodigo == barcode);
    }

    public override async Task<IEnumerable<Barcode>> GetAllAsync()
    {
        return await _context.Barcodes
            .Include(b => b.Product)
            .ToListAsync();
    }
}