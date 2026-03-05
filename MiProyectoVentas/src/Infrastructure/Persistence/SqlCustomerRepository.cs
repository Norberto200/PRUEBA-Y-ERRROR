using Core.Domain;
using Core.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace Infrastructure.Persistence;

/// <summary>
/// Implementación de persistencia para Clientes optimizada para Native AOT.
/// Evita el uso de reflexión mediante mapeo manual con SqlDataReader.
/// </summary>
public sealed class SqlCustomerRepository(IConfiguration configuration) : ICustomerRepository
{
    private readonly string _connectionString = configuration.GetConnectionString("DefaultConnection") 
        ?? throw new InvalidOperationException("La cadena de conexión 'DefaultConnection' no está configurada.");

    /// <summary>
    /// Obtiene un cliente por su correo electrónico.
    /// </summary>
    public async ValueTask<Customer?> GetByEmailAsync(string email, CancellationToken ct = default)
    {
        const string sql = "SELECT CustomerId, FullName, Email, IsActive FROM Customers WHERE Email = @Email";

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Email", SqlDbType.NVarChar, 255).Value = email;

        await connection.OpenAsync(ct);
        await using var reader = await command.ExecuteReaderAsync(CommandBehavior.SingleRow, ct);

        if (await reader.ReadAsync(ct))
        {
            var customer = new Customer(
                reader.GetInt32(0), // CustomerId
                reader.GetString(1) // FullName
            )
            {
                Email = reader.GetString(2),
                IsActive = reader.GetBoolean(3)
            };
            return customer;
        }

        return null;
    }

    /// <summary>
    /// Registra un nuevo cliente.
    /// </summary>
    public async ValueTask AddAsync(Customer customer, CancellationToken ct = default)
    {
        const string sql = """
            INSERT INTO Customers (FullName, Email, IsActive) 
            VALUES (@FullName, @Email, @IsActive);
            SELECT SCOPE_IDENTITY();
            """;

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        
        command.Parameters.Add("@FullName", SqlDbType.NVarChar, 200).Value = customer.FullName;
        command.Parameters.Add("@Email", SqlDbType.NVarChar, 255).Value = customer.Email;
        command.Parameters.Add("@IsActive", SqlDbType.Bit).Value = customer.IsActive;

        await connection.OpenAsync(ct);
        
        // Ejecutamos y obtenemos el ID generado si es necesario actualizar la entidad
        var result = await command.ExecuteScalarAsync(ct);
        
        // Nota: En una implementación real, podríamos asignar el ID de vuelta al objeto de dominio
        // si el diseño lo permite (ej: customer.Id = Convert.ToInt32(result)).
    }
}
