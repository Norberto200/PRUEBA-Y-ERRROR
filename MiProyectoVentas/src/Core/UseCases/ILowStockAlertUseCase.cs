using Core.Entities;

namespace Core.UseCases;

/// <summary>
/// Contrato para el caso de uso de detección de inventario crítico.
/// </summary>
public interface ILowStockAlertUseCase
{
    /// <summary>
    /// Identifica productos cuyo stock es igual o inferior al umbral especificado mediante streaming.
    /// </summary>
    /// <param name="threshold">Cantidad máxima permitida antes de emitir la alerta.</param>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>Flujo asíncrono de productos con bajo inventario.</returns>
    IAsyncEnumerable<Product> ExecuteAsync(int threshold, CancellationToken ct = default);
}
