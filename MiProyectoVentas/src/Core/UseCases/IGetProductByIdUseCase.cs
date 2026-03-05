using Core.Entities;

namespace Core.UseCases;

/// <summary>
/// Retrieves a single product by its unique identifier.
/// </summary>
public interface IGetProductByIdUseCase
{
    Task<Product?> ExecuteAsync(int productId, CancellationToken ct = default);
}
