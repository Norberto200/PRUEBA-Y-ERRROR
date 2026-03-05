using Application;
using Infrastructure;
using MiAppVentas.UI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

// Configuración del Host para .NET 10
var builder = Host.CreateApplicationBuilder(args);

// Registro de Capas y Soporte UI
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();
builder.Services.AddScoped<ProductCliHandler>();
builder.Services.AddScoped<SaleCliHandler>();

using IHost host = builder.Build();

// Arte ASCII y Encabezado
const string Header = """
    =========================================
       SISTEMA DE GESTION DE VENTAS v1.0
    =========================================
    """;

bool exit = false;
using var cts = new CancellationTokenSource();

Console.WriteLine(Header);

while (!exit)
{
    Console.WriteLine("""
    MENU PRINCIPAL
    --- PRODUCTOS ---
    1. Consultar todos los productos
    2. Consultar producto por ID
    3. Registrar nuevo producto
    4. Actualizar stock de producto
    5. Alerta de stock bajo
    
    --- VENTAS ---
    6. Historial de ventas
    7. Ver detalle de venta
    8. Registrar nueva venta
    
    0. Salir
    """);
    Console.Write("Seleccione una opcion: ");

    string? option = Console.ReadLine();

    // Gestión de Scope Manual para Servicios Scoped
    using var scope = host.Services.CreateScope();
    var productHandler = scope.ServiceProvider.GetRequiredService<ProductCliHandler>();
    var saleHandler = scope.ServiceProvider.GetRequiredService<SaleCliHandler>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

    try
    {
        switch (option)
        {
            case "1":
                await productHandler.ListAllProductsAsync(cts.Token);
                break;
            case "2":
                await productHandler.ShowProductByIdAsync(cts.Token);
                break;
            case "3":
                await productHandler.RegisterNewProductAsync(cts.Token);
                break;
            case "4":
                await productHandler.UpdateProductStockAsync(cts.Token);
                break;
            case "5":
                await productHandler.ListLowStockProductsAsync(cts.Token);
                break;
            case "6":
                await saleHandler.ListAllSalesAsync(cts.Token);
                break;
            case "7":
                await saleHandler.ShowSaleDetailsAsync(cts.Token);
                break;
            case "8":
                await saleHandler.RegisterNewSaleAsync(cts.Token);
                break;
            case "0":
                exit = true;
                Console.WriteLine("Saliendo del sistema...");
                break;
            default:
                Console.WriteLine("Opcion no valida. Intente de nuevo.");
                break;
        }
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Error inesperado en el flujo principal.");
        Console.WriteLine($"Error critico: {ex.Message}");
    }

    if (!exit)
    {
        Console.WriteLine("\nPresione Enter para continuar...");
        if (Console.IsInputRedirected)
        {
            Console.ReadLine();
        }
        else
        {
            Console.ReadKey(intercept: true);
        }

        if (!Console.IsOutputRedirected)
        {
            Console.Clear();
        }
        Console.WriteLine(Header);
    }
}
