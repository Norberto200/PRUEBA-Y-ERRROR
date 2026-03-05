namespace Core.Entities;

/// <summary>
/// Representa el encabezado de una venta y gestiona sus detalles.
/// </summary>
public class Sale(string folio)
{
    public int SaleID { get; init; }
    public string Folio { get; init; } = folio ?? throw new ArgumentNullException(nameof(folio));
    public DateTime SaleDate { get; init; } = DateTime.Now;
    public SaleStatus Status { get; set; } = SaleStatus.Pending;

    /// <summary>
    /// Lista de detalles asociados a la venta.
    /// </summary>
    public List<SaleDetail> Details { get; } = [];

    /// <summary>
    /// Suma total de artículos en la venta.
    /// </summary>
    public int TotalItems => Details.Sum(d => d.Quantity);

    /// <summary>
    /// Importe total de la venta calculado dinámicamente.
    /// </summary>
    public decimal TotalSale => Details.Sum(d => d.TotalDetail);

    /// <summary>
    /// Agrega un detalle a la venta.
    /// </summary>
    public void AddDetail(Product product, int quantity)
    {
        if (product.Stock < quantity)
            throw new InvalidOperationException($"Stock insuficiente para {product.Name}.");

        Details.Add(new SaleDetail(product, quantity));
    }
}
