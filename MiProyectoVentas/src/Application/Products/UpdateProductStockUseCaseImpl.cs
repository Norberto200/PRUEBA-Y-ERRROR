using Core.Repositories;
using Core.UseCases;

namespace Application.Products;

public sealed class UpdateProductStockUseCaseImpl(IProductRepository repository) : IUpdateProductStockUseCase
{
    public async Task ExecuteAsync(int productId, int newStock, CancellationToken ct = default)
    {
        if (newStock < 0)
            throw new ArgumentException("Stock cannot be negative.");

        var existing = await repository.GetByIdAsync(productId, ct);
        if (existing == null)
            throw new KeyNotFoundException($"Product with ID {productId} not found.");

        await repository.UpdateStockAsync(productId, newStock, ct);
    }
}
