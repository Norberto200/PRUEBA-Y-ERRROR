using Core.Entities;
using Core.Repositories;

namespace Core.UseCases;

/// <summary>
/// Searches for products based on dynamic filtering criteria.
/// </summary>
public interface IFindProductsUseCase
{
    Task<IEnumerable<Product>> ExecuteAsync(ProductFilter filter, CancellationToken ct = default);
}
