using Core.Entities;
using Core.Repositories;
using Core.UseCases;

namespace Application.Sales;

public sealed class FetchSaleByIdUseCaseImpl(ISaleRepository repository) : IFetchSaleByIdUseCase
{
    public Task<Sale?> ExecuteAsync(int saleId, CancellationToken ct = default) => 
        repository.GetByIdAsync(saleId, ct);
}
