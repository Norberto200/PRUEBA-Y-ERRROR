namespace Infrastructure.Models.Data;

/// <summary>
/// Representa el registro de la tabla 'Producto' en SQL Server.
/// Optimizado para Native AOT y mapeo manual.
/// </summary>
public partial class ProductoEntity(int productoId, string sku)
{
    public int ProductoID { get; init; } = productoId;
    public string Nombre { get; set; } = string.Empty;
    public string SKU { get; init; } = sku;
    public string? Marca { get; set; }

    public decimal Precio
    {
        get => field;
        set => field = value < 0 ? throw new ArgumentException("PrecioEntity: El valor no puede ser negativo.") : value;
    }

    public int Stock
    {
        get => field;
        set => field = value < 0 ? throw new ArgumentException("StockEntity: El valor no puede ser negativo.") : value;
    }
}
