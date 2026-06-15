using FarmacorpPOS.Application.Interfaces;
using FarmacorpPOS.Domain.Entities;
using FarmacorpPOS.Domain.Rules;
using FarmacorpPOS.Application.Strategies;

namespace FarmacorpPOS.Application.Services;

public class SaleService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly BusinessRuleContext _businessRuleContext;

    public SaleService(IUnitOfWork unitOfWork,

        BusinessRuleContext businessRuleContext)
    {
        _unitOfWork = unitOfWork;
        _businessRuleContext = businessRuleContext;
    }

    public async Task<Sale> SellAsync( string productUniqueCode)
    {
        var product =
            await _unitOfWork.Products
                .GetByUniqueCodeAsync(productUniqueCode);

        if (product is null)
            throw new Exception("Producto no encontrado.");

        IBusinessRuleStrategy strategy = _businessRuleContext.CurrentStrategy;

        if (!strategy.CanSell(product.Stock))
            throw new Exception("Stock insuficiente.");

        decimal finalPrice = product.Price;

        if (product.ProductCategories.Count == 1)
        {
            finalPrice =
                strategy.ApplyDiscount(product.Price);
        }

        product.Stock--;

        var sale = new Sale
        {
            Id = Guid.NewGuid(),
            ProductId = product.Id,
            ProductUniqueCodigo = Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper(),
            FinalPrice = finalPrice,
            SaleDate = DateTime.UtcNow
        };

        await _unitOfWork.Sales.AddAsync(sale);

        _unitOfWork.Products.Update(product);

        await _unitOfWork.SaveChangesAsync();

        return sale;
    }

    public async Task<IEnumerable<Sale>> GetAllAsync()
    {
        return await _unitOfWork.Sales.GetAllAsync();
    }

    public async Task<Sale> SellByBarcodeAsync(string barcode)
    {
        var barcodeEntity =
            await _unitOfWork.Barcodes
                .GetByCodeAsync(barcode);

        if (barcodeEntity is null)
            throw new Exception("Código de barra no encontrado");

        return await SellAsync(
            barcodeEntity.Product.UniqueCodigo
            );
    }
}