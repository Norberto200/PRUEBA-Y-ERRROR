using Core.Entities;
using Core.Repositories;

namespace Core.UseCases;

/// <summary>
/// Retrieves a collection of sales based on specific domain filters.
/// </summary>
public interface IFetchSalesByFilterUseCase
{
    Task<IEnumerable<Sale>> ExecuteAsync(SaleFilter filter, CancellationToken ct = default);
}
