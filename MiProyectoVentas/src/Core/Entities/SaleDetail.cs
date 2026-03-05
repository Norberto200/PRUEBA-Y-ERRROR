namespace Core.Entities;

/// <summary>
/// Detalle individual de una línea de venta.
/// </summary>
public class SaleDetail(Product product, int quantity)
{
    public int DetalleID { get; init; }
    public int VentaID { get; init; }
    public Product Product { get; init; } = product ?? throw new ArgumentNullException(nameof(product));
    
    public int ProductoID => Product.ProductID;

    /// <summary>
    /// Precio unitario capturado al momento de la venta para preservar el histórico.
    /// </summary>
    public decimal UnitPrice { get; init; } = product.Price;

    public int Quantity
    {
        get => field;
        set => field = value <= 0 ? throw new ArgumentException("La cantidad debe ser mayor a cero.") : value;
    } = quantity;

    /// <summary>
    /// Total calculado para esta línea de detalle.
    /// </summary>
    public decimal TotalDetail => UnitPrice * Quantity;
}
