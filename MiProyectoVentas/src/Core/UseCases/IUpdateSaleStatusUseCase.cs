using Core.Entities;

namespace Core.UseCases;

/// <summary>
/// Updates the status of an existing sale.
/// </summary>
public interface IUpdateSaleStatusUseCase
{
    Task ExecuteAsync(int saleId, SaleStatus newStatus, CancellationToken ct = default);
}
