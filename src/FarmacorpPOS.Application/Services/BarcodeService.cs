using FarmacorpPOS.Application.Interfaces;
using FarmacorpPOS.Domain.Entities;

namespace FarmacorpPOS.Application.Services;

public class BarcodeService
{
    private readonly IUnitOfWork _unitOfWork;

    public BarcodeService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Barcode> CreateAsync(
        Guid productId)
    {
        var code = new Barcode
        {
            Id = Guid.NewGuid(),
            ProductId = productId,
            UniqueCodigo = Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper(),
        };

        await _unitOfWork.Barcodes.AddAsync(code);
        await _unitOfWork.SaveChangesAsync();

        return code;
    }

    public async Task<Barcode?> FindAsync(string barcode)
    {
        return await _unitOfWork.Barcodes.GetByCodeAsync(barcode);
    }

    public async Task<IEnumerable<Barcode>> GetAllAsync()
    {
        return await _unitOfWork.Barcodes.GetAllAsync();
    }
}