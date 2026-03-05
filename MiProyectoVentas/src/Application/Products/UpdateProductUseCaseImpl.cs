using Core.Entities;
using Core.Repositories;
using Core.UseCases;

namespace Application.Products;

public sealed class UpdateProductUseCaseImpl(IProductRepository repository) : IUpdateProductUseCase
{
    public async Task ExecuteAsync(Product product, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(product);
        
        var existing = await repository.GetByIdAsync(product.ProductID, ct);
        if (existing == null)
            throw new KeyNotFoundException($"Product with ID {product.ProductID} not found.");

        await repository.UpdateAsync(product, ct);
    }
}
