using System;
using System.Collections.Generic;

namespace FarmacorpPOS.Domain.Entities;


public class Category
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public ICollection<ProductCategory> ProductCategories { get; set; } = new List<ProductCategory>();
}