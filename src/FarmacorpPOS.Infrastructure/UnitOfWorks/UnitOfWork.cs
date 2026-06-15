using FarmacorpPOS.Application.Interfaces;
using FarmacorpPOS.Persistence.Context;

namespace FarmacorpPOS.Infrastructure.UnitOfWorks;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public IProductRepository Products { get; }

    public ICategoryRepository Categories { get; }

    public IBarcodeRepository Barcodes { get; }
    
    public ISaleRepository Sales { get; }

    public UnitOfWork(
        AppDbContext context,
        IProductRepository productRepository,
        ICategoryRepository categoryRepository,
        IBarcodeRepository barcodeRepository,
        ISaleRepository saleRepository)
    {
        _context = context;

        Products = productRepository;
        Categories = categoryRepository;
        Barcodes = barcodeRepository;
        Sales = saleRepository;
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}