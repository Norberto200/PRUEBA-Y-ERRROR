namespace Core.Entities;

/// <summary>
/// Representa un producto en el catálogo del sistema.
/// </summary>
public class Product(int productId, string name, string sku)
{
    public int ProductID { get; init; } = productId;
    public string Name { get; set; } = name;
    public string SKU { get; init; } = sku;
    public string? Brand { get; set; }

    /// <summary>
    /// Precio del producto. Valida que no sea negativo usando C# 14 'field'.
    /// </summary>
    public decimal Price
    {
        get => field;
        set => field = value < 0 ? throw new ArgumentException("El precio no puede ser negativo.") : value;
    }

    /// <summary>
    /// Existencias en inventario. Valida que no sea negativo usando C# 14 'field'.
    /// </summary>
    public int Stock
    {
        get => field;
        set => field = value < 0 ? throw new ArgumentException("El stock no puede ser negativo.") : value;
    }
}
