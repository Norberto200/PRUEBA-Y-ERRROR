using Core.Entities;
using Core.Repositories;
using Core.UseCases;

namespace Application.Products;

public sealed class GetAllProductsUseCaseImpl(IProductRepository repository) : IGetAllProductsUseCase
{
    public IAsyncEnumerable<Product> ExecuteAsync(CancellationToken ct = default) => 
        repository.GetAllAsync(ct);
}
