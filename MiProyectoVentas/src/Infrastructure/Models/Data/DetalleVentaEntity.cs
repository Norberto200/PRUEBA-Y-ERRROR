namespace Infrastructure.Models.Data;

/// <summary>
/// Representa el registro de la tabla 'DetalleVenta' en SQL Server.
/// </summary>
public partial class DetalleVentaEntity(int detalleId, int ventaId, int productoId)
{
    public int DetalleID { get; init; } = detalleId;
    public int VentaID { get; init; } = ventaId;
    public int ProductoID { get; init; } = productoId;

    public decimal PrecioUnitario
    {
        get => field;
        set => field = value < 0 ? throw new ArgumentException("PrecioUnitarioEntity: El valor no puede ser negativo.") : value;
    }

    public int Cantidad
    {
        get => field;
        set => field = value > 0 ? value : throw new ArgumentException("CantidadEntity: Debe ser mayor a cero.");
    }

    public decimal TotalDetalle
    {
        get => field;
        set => field = value < 0 ? throw new ArgumentException("TotalDetalleEntity: El valor no puede ser negativo.") : value;
    }
}
