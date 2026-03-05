using Core.Entities;
using Core.UseCases;
using Microsoft.Extensions.Logging;

namespace MiAppVentas.UI;

/// <summary>
/// Manejador de interfaz de usuario para operaciones de ventas.
/// </summary>
public sealed class SaleCliHandler(
    IFetchAllSalesUseCase fetchAllSalesUseCase,
    IFetchSaleByIdUseCase fetchSaleByIdUseCase,
    ICreateSaleUseCase createSaleUseCase,
    IGetProductByIdUseCase getProductByIdUseCase,
    ILogger<SaleCliHandler> logger)
{
    public async Task ListAllSalesAsync(CancellationToken ct)
    {
        Console.WriteLine("\n--- Historial de Ventas ---");
        Console.WriteLine($"{"ID",-5} | {"Folio",-15} | {"Fecha",-20} | {"Total",-10} | {"Status",-10}");
        Console.WriteLine(new string('-', 65));

        await foreach (var s in fetchAllSalesUseCase.ExecuteAsync(ct))
        {
            Console.WriteLine($"{s.SaleID,-5} | {s.Folio,-15} | {s.SaleDate,-20:yyyy-MM-dd HH:mm} | {s.TotalSale,10:C2} | {s.Status,-10}");
        }
        Console.WriteLine("-----------------------------\n");
    }

    public async Task ShowSaleDetailsAsync(CancellationToken ct)
    {
        Console.Write("\nIngrese el ID de la venta: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Error: El ID debe ser un número entero.");
            return;
        }

        var s = await fetchSaleByIdUseCase.ExecuteAsync(id, ct);
        if (s == null)
        {
            Console.WriteLine($"No se encontró la venta con ID {id}.");
            return;
        }

        Console.WriteLine($"\n--- Venta: {s.Folio} ---");
        Console.WriteLine($"ID: {s.SaleID}");
        Console.WriteLine($"Fecha: {s.SaleDate:yyyy-MM-dd HH:mm:ss}");
        Console.WriteLine($"Status: {s.Status}");
        Console.WriteLine($"Total: {s.TotalSale:C2}");
        Console.WriteLine("\nDetalles:");
        Console.WriteLine($"{"Producto",-30} | {"Cant",-5} | {"P. Unit",-10} | {"Subtotal",-10}");
        Console.WriteLine(new string('-', 60));

        foreach (var d in s.Details)
        {
            Console.WriteLine($"{d.Product.Name,-30} | {d.Quantity,5} | {d.UnitPrice,10:C2} | {d.TotalDetail,10:C2}");
        }
        Console.WriteLine("-----------------------------\n");
    }

    public async Task RegisterNewSaleAsync(CancellationToken ct)
    {
        Console.WriteLine("\n--- Registrar Nueva Venta ---");
        
        string folio = $"V-{DateTime.Now:yyyyMMdd-HHmmss}";
        var sale = new Sale(folio);

        bool addingProducts = true;
        while (addingProducts)
        {
            Console.Write("\nIngrese ID del producto (o '0' para finalizar): ");
            if (!int.TryParse(Console.ReadLine(), out int productId))
            {
                Console.WriteLine("Error: Ingrese un ID válido.");
                continue;
            }

            if (productId == 0)
            {
                if (sale.Details.Count == 0)
                {
                    Console.WriteLine("Debe agregar al menos un producto.");
                    continue;
                }
                addingProducts = false;
                break;
            }

            var product = await getProductByIdUseCase.ExecuteAsync(productId, ct);
            if (product == null)
            {
                Console.WriteLine("Error: Producto no encontrado.");
                continue;
            }

            Console.WriteLine($"Producto: {product.Name} (Stock: {product.Stock}, Precio: {product.Price:C2})");
            Console.Write("Cantidad: ");
            if (!int.TryParse(Console.ReadLine(), out int quantity) || quantity <= 0)
            {
                Console.WriteLine("Error: Cantidad inválida.");
                continue;
            }

            try
            {
                sale.AddDetail(product, quantity);
                Console.WriteLine($"Agregado: {product.Name} x{quantity}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        Console.WriteLine($"\nTotal de la venta: {sale.TotalSale:C2}");
        Console.Write("¿Confirmar venta? (S/N): ");
        if (Console.ReadLine()?.Trim().ToUpper() == "S")
        {
            try
            {
                var result = await createSaleUseCase.ExecuteAsync(sale, ct);
                Console.WriteLine($"\n¡Venta registrada con éxito! Folio: {result.Folio} ID: {result.SaleID}");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error al registrar la venta.");
                Console.WriteLine($"Error al guardar la venta: {ex.Message}");
            }
        }
        else
        {
            Console.WriteLine("Venta cancelada.");
        }
    }
}
