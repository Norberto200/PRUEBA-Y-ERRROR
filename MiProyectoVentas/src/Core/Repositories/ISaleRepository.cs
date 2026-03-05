using Core.Entities;

namespace Core.Repositories;

/// <summary>
/// Contract for managing persistence of the Sale aggregate root.
/// Optimized for .NET 10 high-performance CLI applications.
/// </summary>
public interface ISaleRepository
{
    /// <summary>
    /// Retrieves all sales as an asynchronous stream.
    /// Useful for large datasets to minimize memory footprint.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A stream of Sale aggregates.</returns>
    IAsyncEnumerable<Sale> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Finds a specific sale by its unique database identifier.
    /// Includes the full collection of SaleDetail.
    /// </summary>
    /// <param name="saleId">Database primary key.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The Sale aggregate if found; otherwise, null.</returns>
    Task<Sale?> GetByIdAsync(int saleId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Searches for sales matching the provided criteria.
    /// </summary>
    /// <param name="filter">Filtering object (Folio, Date range, Status).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A collection of matching Sale aggregates.</returns>
    Task<IEnumerable<Sale>> FindAsync(SaleFilter filter, CancellationToken cancellationToken = default);

    /// <summary>
    /// Persists a new sale aggregate, including all its lines (SaleDetail).
    /// </summary>
    /// <param name="sale">The domain sale object to persist.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The persisted sale with its generated Identity ID.</returns>
    /// <exception cref="InvalidOperationException">Thrown if stock is insufficient during persistence.</exception>
    Task<Sale> AddAsync(Sale sale, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing sale header and manages the replacement/update of its details.
    /// </summary>
    /// <param name="sale">The sale aggregate with updated state.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task UpdateAsync(Sale sale, CancellationToken cancellationToken = default);
}
