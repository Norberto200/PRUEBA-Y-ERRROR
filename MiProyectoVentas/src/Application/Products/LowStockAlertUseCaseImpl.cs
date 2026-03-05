using Core.Entities;
using Core.Repositories;
using Core.UseCases;
using System.Runtime.CompilerServices;

namespace Application.Products;

/// <summary>
/// Implementación del caso de uso de alertas de stock bajo.
/// Optimizado para .NET 10 y Native AOT evitando asignaciones innecesarias de memoria.
/// </summary>
/// <param name="productRepository">Repositorio de productos.</param>
public sealed class LowStockAlertUseCaseImpl(IProductRepository productRepository) : ILowStockAlertUseCase
{
    /// <summary>
    /// Ejecuta la detección de productos críticos mediante streaming asíncrono.
    /// </summary>
    public async IAsyncEnumerable<Product> ExecuteAsync(
        int threshold, 
        [EnumeratorCancellation] CancellationToken ct = default)
    {
        // Iteramos directamente sobre el flujo de datos del repositorio
        // Esto evita materializar listas completas en memoria y optimiza el runtime.
        await foreach (var product in productRepository.GetAllAsync(ct))
        {
            if (product.Stock <= threshold)
            {
                yield return product;
            }
        }
    }
}
