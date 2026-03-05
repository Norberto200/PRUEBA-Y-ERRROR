using Core.Entities;
using Core.Repositories;
using Core.UseCases;

namespace Application.Products;

public sealed class FindProductsUseCaseImpl(IProductRepository repository) : IFindProductsUseCase
{
    public Task<IEnumerable<Product>> ExecuteAsync(ProductFilter filter, CancellationToken ct = default) => 
        repository.FindAsync(filter, ct);
}
