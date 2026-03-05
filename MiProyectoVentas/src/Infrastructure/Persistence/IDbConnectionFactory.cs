using System.Data;

namespace Infrastructure.Persistence;

/// <summary>
/// Define una factoría para gestionar conexiones a la base de datos de forma segura.
/// </summary>
public interface IDbConnectionFactory
{
    /// <summary>
    /// Crea y devuelve una nueva conexión SQL abierta.
    /// </summary>
    Task<IDbConnection> CreateConnectionAsync(CancellationToken ct = default);
}
