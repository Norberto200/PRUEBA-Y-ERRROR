using Core.Entities;

namespace Core.Repositories;

/// <summary>
/// Contrato para la gestión de persistencia de productos.
/// Esta abstracción es pura y no tiene conocimiento de la infraestructura.
/// </summary>
public interface IProductRepository
{
    /// <summary>
    /// Recupera todos los productos mediante streaming asíncrono.
    /// </summary>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>Flujo de productos desde la base de datos.</returns>
    IAsyncEnumerable<Product> GetAllAsync(CancellationToken ct = default);

    /// <summary>
    /// Busca un producto por su identificador único.
    /// </summary>
    /// <returns>El producto si existe; de lo contrario, null.</returns>
    Task<Product?> GetByIdAsync(int productId, CancellationToken ct = default);

    /// <summary>
    /// Realiza una búsqueda filtrada de productos.
    /// </summary>
    /// <param name="filter">Objeto con los criterios de filtrado.</param>
    /// <returns>Colección de productos que coinciden con los criterios.</returns>
    Task<IEnumerable<Product>> FindAsync(ProductFilter filter, CancellationToken ct = default);

    /// <summary>
    /// Registra un nuevo producto en el sistema.
    /// </summary>
    /// <param name="product">Objeto de dominio a persistir.</param>
    /// <returns>El identificador generado por la base de datos.</returns>
    Task<int> AddAsync(Product product, CancellationToken ct = default);

    /// <summary>
    /// Actualiza la información de un producto existente.
    /// </summary>
    /// <param name="product">Objeto de dominio con los cambios.</param>
    Task UpdateAsync(Product product, CancellationToken ct = default);

    /// <summary>
    /// Realiza una actualización atómica del stock de un producto.
    /// </summary>
    /// <param name="productId">ID del producto.</param>
    /// <param name="newStock">Nueva cantidad disponible.</param>
    Task UpdateStockAsync(int productId, int newStock, CancellationToken ct = default);
}
