using BuildingBlocks.CQRS;

namespace Catalog.Application.Products.Commands.CreateProduct;
public record CreateProductResult(Guid ProductId); // Represents the result of creating a product and contains the generated ProductId (Ürün oluşturma işleminin sonucunu temsil eder ve oluşturulan ProductId bilgisini içerir)

public record CreateProductCommand(string Name, List<string> Category, string Description, string ImageFile, decimal Price) : ICommand<CreateProductResult>; // Represents a command that creates a new product (Yeni bir ürün oluşturma işlemini temsil eden command)