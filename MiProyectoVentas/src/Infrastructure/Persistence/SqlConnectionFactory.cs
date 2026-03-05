using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System.Data;

namespace Infrastructure.Persistence;

/// <summary>
/// Opciones de configuración para la base de datos con validación nativa.
/// </summary>
public class DatabaseOptions
{
    public required string ConnectionString 
    { 
        get => field; 
        set => field = string.IsNullOrWhiteSpace(value) 
            ? throw new ArgumentException("La cadena de conexión no puede estar vacía.") 
            : value; 
    }
}

/// <summary>
/// Implementación de la factoría para SQL Server optimizada para .NET 10.
/// </summary>
public sealed class SqlConnectionFactory(IOptions<DatabaseOptions> options) : IDbConnectionFactory
{
    private readonly string _connectionString = options.Value.ConnectionString;

    public async Task<IDbConnection> CreateConnectionAsync(CancellationToken ct = default)
    {
        var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(ct);
        return connection;
    }
}
