using Core.Entities;
using Core.Repositories;
using Core.UseCases;

namespace Application.Sales;

public sealed class UpdateSaleStatusUseCaseImpl(ISaleRepository repository) : IUpdateSaleStatusUseCase
{
    public async Task ExecuteAsync(int saleId, SaleStatus newStatus, CancellationToken ct = default)
    {
        var existing = await repository.GetByIdAsync(saleId, ct);
        if (existing == null)
            throw new KeyNotFoundException($"Sale with ID {saleId} not found.");

        existing.Status = newStatus;
        await repository.UpdateAsync(existing, ct);
    }
}
