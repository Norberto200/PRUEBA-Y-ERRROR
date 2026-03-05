namespace Core.Repositories;

/// <summary>
/// Criterios de búsqueda para productos.
/// Diseñado como un objeto de transferencia de datos inmutable.
/// </summary>
public record ProductFilter(
    string? Name = null,
    string? SKU = null,
    string? Brand = null,
    decimal? MinPrice = null,
    decimal? MaxPrice = null,
    bool? OnlyWithStock = null
);
