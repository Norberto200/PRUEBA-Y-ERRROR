using Core.Entities;
using Infrastructure.Models.Data;

namespace Infrastructure.Mappers;

/// <summary>
/// Orquestador de mapeo ultra-eficiente para el agregado de Ventas.
/// Optimizado para .NET 10 y Native AOT.
/// </summary>
public static class SaleMapper
{
    /// <summary>
    /// Convierte una VentaEntity y sus detalles en un objeto de dominio Sale.
    /// </summary>
    /// <param name="entity">Encabezado de venta desde DB.</param>
    /// <param name="detailEntities">Colección de registros de detalle.</param>
    /// <param name="products">Mapa de productos cargados para asociar a los detalles.</param>
    public static Sale ToDomain(
        this VentaEntity entity, 
        IEnumerable<DetalleVentaEntity> detailEntities, 
        IDictionary<int, Product> products)
    {
        ArgumentNullException.ThrowIfNull(entity);
        ArgumentNullException.ThrowIfNull(detailEntities);

        var sale = new Sale(entity.Folio)
        {
            SaleID = entity.VentaID,
            SaleDate = entity.FechaVenta,
            Status = (SaleStatus)entity.Estatus
        };

        foreach (var detailEntity in detailEntities)
        {
            if (products.TryGetValue(detailEntity.ProductoID, out var product))
            {
                var detail = new SaleDetail(product, detailEntity.Cantidad)
                {
                    DetalleID = detailEntity.DetalleID,
                    VentaID = detailEntity.VentaID
                };
                // Nota: UnitPrice se inicializa en el constructor de SaleDetail desde product.Price,
                // si se requiere el histórico de la DB, se podría asignar después si difiere.
                
                sale.Details.Add(detail);
            }
        }

        return sale;
    }

    /// <summary>
    /// Convierte un objeto de dominio Sale en su representación de persistencia.
    /// </summary>
    /// <returns>Tupla con la entidad de encabezado y la lista de entidades de detalle.</returns>
    public static (VentaEntity Header, List<DetalleVentaEntity> Details) ToPersistence(this Sale domain)
    {
        ArgumentNullException.ThrowIfNull(domain);

        var header = new VentaEntity(domain.SaleID, domain.Folio)
        {
            FechaVenta = domain.SaleDate,
            TotalArticulos = domain.TotalItems,
            TotalVenta = domain.TotalSale,
            Estatus = (byte)domain.Status
        };

        var details = domain.Details.Select(d => new DetalleVentaEntity(d.DetalleID, domain.SaleID, d.ProductoID)
        {
            PrecioUnitario = d.UnitPrice,
            Cantidad = d.Quantity,
            TotalDetalle = d.TotalDetail
        }).ToList();

        return (header, details);
    }
}
