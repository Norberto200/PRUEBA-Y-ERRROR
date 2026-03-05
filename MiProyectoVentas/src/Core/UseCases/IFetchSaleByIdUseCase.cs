using Core.Entities;

namespace Core.UseCases;

/// <summary>
/// Retrieves a specific sale and its details by its unique identifier.
/// </summary>
public interface IFetchSaleByIdUseCase
{
    Task<Sale?> ExecuteAsync(int saleId, CancellationToken ct = default);
}
