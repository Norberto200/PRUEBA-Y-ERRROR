using Core.Entities;

namespace Core.UseCases;

/// <summary>
/// Registers a new product into the catalog.
/// </summary>
public interface ICreateProductUseCase
{
    Task<int> ExecuteAsync(Product product, CancellationToken ct = default);
}
