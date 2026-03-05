using Core.Entities;
using Core.Repositories;
using Core.UseCases;

namespace Application.Products;

public sealed class GetProductByIdUseCaseImpl(IProductRepository repository) : IGetProductByIdUseCase
{
    public Task<Product?> ExecuteAsync(int productId, CancellationToken ct = default) => 
        repository.GetByIdAsync(productId, ct);
}
