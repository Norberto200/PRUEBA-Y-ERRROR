using Core.Entities;
using Core.Repositories;
using Core.UseCases;

namespace Application.Sales;

public sealed class CreateSaleUseCaseImpl(
    ISaleRepository saleRepository,
    IProductRepository productRepository) : ICreateSaleUseCase
{
    public async Task<Sale> ExecuteAsync(Sale sale, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(sale);

        if (sale.Details.Count == 0)
            throw new InvalidOperationException("Cannot create a sale without details.");

        // Verificamos stock y existencia para cada producto antes de persistir
        foreach (var detail in sale.Details)
        {
            var product = await productRepository.GetByIdAsync(detail.ProductoID, ct);
            if (product == null)
                throw new KeyNotFoundException($"Product with ID {detail.ProductoID} not found.");

            if (product.Stock < detail.Quantity)
                throw new InvalidOperationException($"Insufficient stock for product {product.Name}. Available: {product.Stock}");
        }

        // Persistimos el agregado completo
        var createdSale = await saleRepository.AddAsync(sale, ct);

        // Actualizamos el stock de los productos (Lógica de orquestación de aplicación)
        foreach (var detail in createdSale.Details)
        {
            var product = await productRepository.GetByIdAsync(detail.ProductoID, ct);
            await productRepository.UpdateStockAsync(product!.ProductID, product.Stock - detail.Quantity, ct);
        }

        return createdSale;
    }
}
