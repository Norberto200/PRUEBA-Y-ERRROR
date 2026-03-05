using Core.Entities;
using Infrastructure.Models.Data;

namespace Infrastructure.Mappers;

/// <summary>
/// Proporciona métodos de extensión ultra-eficientes para el mapeo de productos.
/// Diseñado para compatibilidad total con Native AOT en .NET 10.
/// </summary>
public static class ProductMapper
{
    /// <summary>
    /// Convierte una entidad de persistencia en un objeto de dominio.
    /// </summary>
    /// <param name="entity">Registro de base de datos.</param>
    /// <returns>Instancia de Product en el dominio.</returns>
    public static Product ToDomain(this ProductoEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        var product = new Product(entity.ProductoID, entity.Nombre, entity.SKU)
        {
            Brand = entity.Marca,
            Price = entity.Precio,
            Stock = entity.Stock
        };

        return product;
    }

    /// <summary>
    /// Convierte un objeto de dominio en una entidad de persistencia.
    /// </summary>
    /// <param name="domain">Objeto de negocio.</param>
    /// <returns>Entidad preparada para persistencia.</returns>
    public static ProductoEntity ToEntity(this Product domain)
    {
        ArgumentNullException.ThrowIfNull(domain);

        var entity = new ProductoEntity(domain.ProductID, domain.SKU)
        {
            Nombre = domain.Name,
            Marca = domain.Brand,
            Precio = domain.Price,
            Stock = domain.Stock
        };

        return entity;
    }
}
