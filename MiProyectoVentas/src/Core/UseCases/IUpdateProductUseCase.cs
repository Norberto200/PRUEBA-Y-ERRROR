using Core.Entities;

namespace Core.UseCases;

/// <summary>
/// Updates all relevant information of an existing product.
/// </summary>
public interface IUpdateProductUseCase
{
    Task ExecuteAsync(Product product, CancellationToken ct = default);
}
