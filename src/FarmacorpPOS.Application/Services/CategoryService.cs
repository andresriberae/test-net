using FarmacorpPOS.Application.Interfaces;
using FarmacorpPOS.Domain.Entities;

namespace FarmacorpPOS.Application.Services;

public class CategoryService
{
    private readonly IUnitOfWork _unitOfWork;

    public CategoryService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Category> CreateAsync(string name)
    {
        var category = new Category
        {
            Id = Guid.NewGuid(),
            Name = name
        };

        await _unitOfWork.Categories.AddAsync(category);
        await _unitOfWork.SaveChangesAsync();

        return category;
    }

    public async Task<IEnumerable<Category>> GetAllAsync()
    {
        return await _unitOfWork.Categories.GetAllAsync();
    }

    public async Task<Category?> GetByIdAsync(Guid id)
    {
        return await _unitOfWork.Categories
            .GetByIdAsync(id);
    }
}