using Core.Entities;
using Core.Repositories;
using Core.UseCases;

namespace Application.Sales;

public sealed class FetchSalesByFilterUseCaseImpl(ISaleRepository repository) : IFetchSalesByFilterUseCase
{
    public Task<IEnumerable<Sale>> ExecuteAsync(SaleFilter filter, CancellationToken ct = default) => 
        repository.FindAsync(filter, ct);
}
