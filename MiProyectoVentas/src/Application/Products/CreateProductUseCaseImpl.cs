using Core.Entities;
using Core.Repositories;
using Core.UseCases;

namespace Application.Products;

public sealed class CreateProductUseCaseImpl(IProductRepository repository) : ICreateProductUseCase
{
    public async Task<int> ExecuteAsync(Product product, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(product);
        
        // Validación de SKU único (Lógica de negocio en aplicación)
        var existing = await repository.FindAsync(new ProductFilter(SKU: product.SKU), ct);
        if (existing.Any())
            throw new InvalidOperationException($"Product with SKU {product.SKU} already exists.");

        return await repository.AddAsync(product, ct);
    }
}
