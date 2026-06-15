using FarmacorpPOS.Application.Interfaces;
using FarmacorpPOS.Domain.Entities;
using FarmacorpPOS.Persistence.Context;

namespace FarmacorpPOS.Infrastructure.Repositories;

public class CategoryRepository : Repository<Category>, ICategoryRepository
{
    public CategoryRepository(AppDbContext context)
        : base(context)
    {
    }
}