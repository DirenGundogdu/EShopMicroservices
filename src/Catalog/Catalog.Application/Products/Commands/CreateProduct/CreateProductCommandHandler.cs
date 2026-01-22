using BuildingBlocks.CQRS;
using Catalog.Application.Data;
using Catalog.Domain.Models;

namespace Catalog.Application.Products.Commands.CreateProduct;

public class CreateProductHandler : ICommandHandler<CreateProductCommand, CreateProductResult>
{
    private readonly ICatalogDbContext _context;
    public CreateProductHandler(ICatalogDbContext context) {
        _context = context;
    }
    public async Task<CreateProductResult> Handle(CreateProductCommand command, CancellationToken cancellationToken)
    {
        var product = Product.Create(
            id: Guid.NewGuid(),
            name: command.Name,
            category: command.Category,
            description: command.Description,
            imageFile: command.ImageFile,
            price: command.Price
        );

        _context.Products.Add(product);
        await _context.SaveChangesAsync(cancellationToken);

        return new CreateProductResult(product.Id);
    }
}