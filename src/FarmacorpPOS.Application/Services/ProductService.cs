using FarmacorpPOS.Application.Interfaces;
using FarmacorpPOS.Domain.Entities;
using FarmacorpPOS.Domain.Rules;
using FarmacorpPOS.Application.Strategies;

namespace FarmacorpPOS.Application.Services;

public class ProductService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly BusinessRuleContext _businessRuleContext;

    public ProductService(
        IUnitOfWork unitOfWork,
        BusinessRuleContext businessRuleContext)
    {
        _unitOfWork = unitOfWork;
        _businessRuleContext = businessRuleContext;
    }

    public async Task<Product> CreateProductAsync(
        string name,
        decimal cost,
        int stock,
        bool useGanaMaxRules = false)
    {
        IBusinessRuleStrategy strategy = _businessRuleContext.CurrentStrategy;

        var product = new Product
        {
            Id = Guid.NewGuid(),
            UniqueCodigo = Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper(),
            Name = name,
            Cost = cost,
            Price = strategy.CalculatePrice(cost),
            Stock = stock
        };

        await _unitOfWork.Products.AddAsync(product);

        await _unitOfWork.SaveChangesAsync();

        return product;
    }

    public async Task<IEnumerable<Product>> GetAllAsync()
    {
        return await _unitOfWork.Products.GetAllAsync();
    }

    public async Task<Product?> GetByCodeAsync(string uniqueCode)
    {
        return await _unitOfWork.Products
            .GetByUniqueCodeAsync(uniqueCode);
    }

    public async Task AssignCategoryAsync(
        string productCode,
        Guid categoryId)
    {

        var product =
            await _unitOfWork.Products
                .GetByUniqueCodeAsync(productCode);

        if (product == null)
            throw new Exception("Producto no encontrado");
        bool exists = product.ProductCategories.Any(pc => pc.CategoryId == categoryId);

        if (exists)

            throw new Exception( "La categoría ya está asignada");

        product.ProductCategories.Add( new ProductCategory {
                ProductId = product.Id,
                CategoryId = categoryId
            });

        _unitOfWork.Products.Update(product);
        await _unitOfWork.SaveChangesAsync();

    }

    public async Task UpdateStockAsync(
        string uniqueCode,
        int stock)
    {
        var product =
            await _unitOfWork.Products
                .GetByUniqueCodeAsync(uniqueCode);

        if (product is null)
            throw new Exception("Producto no encontrado.");

        product.Stock += stock;

        _unitOfWork.Products.Update(product);

        await _unitOfWork.SaveChangesAsync();
    }
}