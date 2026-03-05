using Core.Entities;
using Core.Repositories;
using Core.UseCases;

namespace Application.Sales;

public sealed class FetchAllSalesUseCaseImpl(ISaleRepository repository) : IFetchAllSalesUseCase
{
    public IAsyncEnumerable<Sale> ExecuteAsync(CancellationToken ct = default) => 
        repository.GetAllAsync(ct);
}
