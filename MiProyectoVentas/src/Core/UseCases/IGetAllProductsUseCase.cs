using Core.Entities;

namespace Core.UseCases;

/// <summary>
/// Retrieves all products in the system via asynchronous streaming.
/// </summary>
public interface IGetAllProductsUseCase
{
    IAsyncEnumerable<Product> ExecuteAsync(CancellationToken ct = default);
}
