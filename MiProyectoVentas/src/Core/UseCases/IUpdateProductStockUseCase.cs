namespace Core.UseCases;

/// <summary>
/// Specialized use case for atomic stock updates.
/// </summary>
public interface IUpdateProductStockUseCase
{
    Task ExecuteAsync(int productId, int newStock, CancellationToken ct = default);
}
