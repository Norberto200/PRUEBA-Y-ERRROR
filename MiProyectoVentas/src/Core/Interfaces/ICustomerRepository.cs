using Core.Domain;

namespace Core.Interfaces;

/// <summary>
/// Contrato de persistencia para la gestión de clientes.
/// Optimizado para Native AOT y alto rendimiento mediante ValueTask.
/// </summary>
public interface ICustomerRepository
{
    /// <summary>
    /// Recupera un cliente por su dirección de correo electrónico única.
    /// </summary>
    /// <param name="email">El correo electrónico de búsqueda.</param>
    /// <param name="ct">Token para la cancelación de la operación.</param>
    /// <returns>El cliente si existe, de lo contrario null.</returns>
    ValueTask<Customer?> GetByEmailAsync(string email, CancellationToken ct = default);

    /// <summary>
    /// Registra un nuevo cliente en el repositorio de persistencia.
    /// </summary>
    /// <param name="customer">La entidad de dominio Cliente.</param>
    /// <param name="ct">Token para la cancelación de la operación.</param>
    ValueTask AddAsync(Customer customer, CancellationToken ct = default);
}
