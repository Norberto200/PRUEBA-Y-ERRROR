using Core.Entities;
using Core.UseCases;
using Microsoft.Extensions.Logging;

namespace MiAppVentas.UI;

/// <summary>
/// Manejador de interfaz de usuario para operaciones de productos.
/// </summary>
public sealed class ProductCliHandler(
    IGetAllProductsUseCase getAllUseCase,
    IGetProductByIdUseCase getByIdUseCase,
    ICreateProductUseCase createUseCase,
    IUpdateProductStockUseCase updateStockUseCase,
    ILowStockAlertUseCase lowStockUseCase,
    ILogger<ProductCliHandler> logger)
{
    public async Task ListAllProductsAsync(CancellationToken ct)
    {
        Console.WriteLine("\n--- Catálogo de Productos ---");
        Console.WriteLine($"{"ID",-5} | {"Nombre",-30} | {"SKU",-15} | {"Precio",-10} | {"Stock",-5}");
        Console.WriteLine(new string('-', 75));

        await foreach (var p in getAllUseCase.ExecuteAsync(ct))
        {
            Console.WriteLine($"{p.ProductID,-5} | {p.Name,-30} | {p.SKU,-15} | {p.Price,10:C2} | {p.Stock,5}");
        }
        Console.WriteLine("-----------------------------\n");
    }

    public async Task ShowProductByIdAsync(CancellationToken ct)
    {
        Console.Write("\nIngrese el ID del producto: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Error: El ID debe ser un número entero.");
            return;
        }

        var p = await getByIdUseCase.ExecuteAsync(id, ct);
        if (p == null)
        {
            Console.WriteLine($"No se encontró el producto con ID {id}.");
            return;
        }

        Console.WriteLine("\nDetalles del Producto:");
        Console.WriteLine($"ID: {p.ProductID}");
        Console.WriteLine($"Nombre: {p.Name}");
        Console.WriteLine($"SKU: {p.SKU}");
        Console.WriteLine($"Marca: {p.Brand ?? "N/A"}");
        Console.WriteLine($"Precio: {p.Price:C2}");
        Console.WriteLine($"Stock: {p.Stock}");
    }

    public async Task RegisterNewProductAsync(CancellationToken ct)
    {
        Console.WriteLine("\n--- Registro de Nuevo Producto ---");
        
        string name = PromptString("Nombre: ");
        string sku = PromptString("SKU: ");
        string brand = PromptString("Marca (opcional): ");
        decimal price = PromptDecimal("Precio: ");
        int stock = PromptInt("Stock Inicial: ");

        var product = new Product(0, name, sku)
        {
            Brand = string.IsNullOrWhiteSpace(brand) ? null : brand,
            Price = price,
            Stock = stock
        };

        try
        {
            int id = await createUseCase.ExecuteAsync(product, ct);
            Console.WriteLine($"\nExito! Producto registrado con ID: {id}");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error al registrar producto.");
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    public async Task UpdateProductStockAsync(CancellationToken ct)
    {
        Console.Write("\nIngrese el ID del producto a actualizar: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Error: ID inválido.");
            return;
        }

        var p = await getByIdUseCase.ExecuteAsync(id, ct);
        if (p == null)
        {
            Console.WriteLine("Error: Producto no encontrado.");
            return;
        }

        Console.WriteLine($"Producto: {p.Name} (Stock actual: {p.Stock})");
        int newStock = PromptInt("Ingrese el nuevo stock: ");

        try
        {
            await updateStockUseCase.ExecuteAsync(id, newStock, ct);
            Console.WriteLine("Stock actualizado exitosamente.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error al actualizar stock.");
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    public async Task ListLowStockProductsAsync(CancellationToken ct)
    {
        int threshold = PromptInt("\nIngrese el umbral de stock bajo: ");
        
        Console.WriteLine($"\n--- Productos con Stock <= {threshold} ---");
        Console.WriteLine($"{"ID",-5} | {"Nombre",-30} | {"Stock",-5}");
        Console.WriteLine(new string('-', 45));

        int count = 0;
        await foreach (var p in lowStockUseCase.ExecuteAsync(threshold, ct))
        {
            Console.WriteLine($"{p.ProductID,-5} | {p.Name,-30} | {p.Stock,5}");
            count++;
        }

        if (count == 0)
        {
            Console.WriteLine("No se encontraron productos con bajo stock.");
        }
        Console.WriteLine("-----------------------------\n");
    }

    private static string PromptString(string message)
    {
        string? input;
        do
        {
            Console.Write(message);
            input = Console.ReadLine();
        } while (string.IsNullOrWhiteSpace(input));
        return input;
    }

    private static decimal PromptDecimal(string message)
    {
        while (true)
        {
            Console.Write(message);
            if (decimal.TryParse(Console.ReadLine(), out decimal val) && val >= 0) return val;
            Console.WriteLine("Error: Ingrese un precio válido (positivo).");
        }
    }

    private static int PromptInt(string message)
    {
        while (true)
        {
            Console.Write(message);
            if (int.TryParse(Console.ReadLine(), out int val) && val >= 0) return val;
            Console.WriteLine("Error: Ingrese una cantidad válida (entero positivo).");
        }
    }
}
