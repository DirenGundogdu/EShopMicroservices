using BuildingBlocks.Domain;

namespace Catalog.Domain.Models;

public class Product : Entity<Guid>
{
    public string Name { get; private set; } = default!;
    public List<string> Category { get; private set; } = new();
    public string Description { get; private set; } = default!;
    public string ImageFile { get; private set; } = default!;
    public decimal Price { get; private set; }

    public static Product Create(Guid id, string name, List<string> category, string description, string imageFile, decimal price){
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Product name cannot be null or empty", nameof(name));
        }

        if (price <= 0)
        {
            throw new ArgumentException("Product price must be greater than zero", nameof(price));
        }

        var product = new Product {
            Id = id,
            Name = name,
            Category = category,
            Description = description,
            ImageFile = imageFile,
            Price = price
        };
        return product;
    }

    public void UpdatePrice(decimal newPrice) {
        if (newPrice <= 0)
        {
            throw new ArgumentException("Product price must be greater than zero", nameof(newPrice));
        }
        Price = newPrice;
    }
}