using Core.Entities;

namespace Core.UseCases;

/// <summary>
/// Orchestrates the business logic to create and persist a new sale aggregate.
/// </summary>
public interface ICreateSaleUseCase
{
    Task<Sale> ExecuteAsync(Sale sale, CancellationToken ct = default);
}
