using Core.Entities;

namespace Core.UseCases;

/// <summary>
/// Retrieves all sales from the system as an asynchronous stream.
/// </summary>
public interface IFetchAllSalesUseCase
{
    IAsyncEnumerable<Sale> ExecuteAsync(CancellationToken ct = default);
}
