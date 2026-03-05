namespace Infrastructure.Models.Data;

/// <summary>
/// Representa el registro de la tabla 'Venta' en SQL Server.
/// Mapeo 1:1 con el esquema DDL.
/// </summary>
public partial class VentaEntity(int ventaId, string folio)
{
    public int VentaID { get; init; } = ventaId;
    public string Folio { get; init; } = folio;
    public DateTime FechaVenta { get; set; } = DateTime.Now;

    public int TotalArticulos
    {
        get => field;
        set => field = value < 0 ? throw new ArgumentException("TotalArticulosEntity: El valor no puede ser negativo.") : value;
    }

    public decimal TotalVenta
    {
        get => field;
        set => field = value < 0 ? throw new ArgumentException("TotalVentaEntity: El valor no puede ser negativo.") : value;
    }

    /// <summary>
    /// Estatus de la venta (1: Pendiente, 2: Completada, 3: Cancelada).
    /// </summary>
    public byte Estatus
    {
        get => field;
        set => field = (value is >= 1 and <= 3) ? value : throw new ArgumentException("EstatusEntity inválido.");
    }
}
