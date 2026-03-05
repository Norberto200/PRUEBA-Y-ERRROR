namespace Core.Entities;

/// <summary>
/// Define los estados posibles de una venta en el dominio.
/// </summary>
public enum SaleStatus : byte
{
    Pending = 1,
    Completed = 2,
    Cancelled = 3
}
