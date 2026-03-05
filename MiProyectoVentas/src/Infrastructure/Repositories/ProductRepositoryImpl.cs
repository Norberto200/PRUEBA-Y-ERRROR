using Core.Entities;
using Core.Repositories;
using Infrastructure.Mappers;
using Infrastructure.Models.Data;
using Infrastructure.Persistence;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Runtime.CompilerServices;

namespace Infrastructure.Repositories;

/// <summary>
/// Implementación concreta del repositorio de productos.
/// Diseñada específicamente para Native AOT evitando reflexión dinámica.
/// </summary>
public sealed class ProductRepositoryImpl(IDbConnectionFactory connectionFactory) : IProductRepository
{
    private const string SelectBase = "SELECT ProductoID, Nombre, SKU, Marca, Precio, Stock FROM Producto";

    public async IAsyncEnumerable<Product> GetAllAsync([EnumeratorCancellation] CancellationToken ct = default)
    {
        using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync(ct);
        using var command = new SqlCommand(SelectBase, connection);
        using var reader = await command.ExecuteReaderAsync(ct);

        while (await reader.ReadAsync(ct))
        {
            yield return MapFromReader(reader).ToDomain();
        }
    }

    public async Task<Product?> GetByIdAsync(int productId, CancellationToken ct = default)
    {
        using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync(ct);
        using var command = new SqlCommand($"{SelectBase} WHERE ProductoID = @id", connection);
        command.Parameters.AddWithValue("@id", productId);

        using var reader = await command.ExecuteReaderAsync(ct);
        if (await reader.ReadAsync(ct))
        {
            return MapFromReader(reader).ToDomain();
        }

        return null;
    }

    public async Task<IEnumerable<Product>> FindAsync(ProductFilter filter, CancellationToken ct = default)
    {
        using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync(ct);
        
        var sql = new System.Text.StringBuilder(SelectBase);
        sql.Append(" WHERE 1=1");
        
        var command = new SqlCommand(string.Empty, connection);

        if (!string.IsNullOrWhiteSpace(filter.Name))
        {
            sql.Append(" AND Nombre LIKE @name");
            command.Parameters.AddWithValue("@name", $"%{filter.Name}%");
        }

        if (!string.IsNullOrWhiteSpace(filter.SKU))
        {
            sql.Append(" AND SKU = @sku");
            command.Parameters.AddWithValue("@sku", filter.SKU);
        }

        command.CommandText = sql.ToString();
        var products = new List<Product>();

        using var reader = await command.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            products.Add(MapFromReader(reader).ToDomain());
        }

        return products;
    }

    public async Task<int> AddAsync(Product product, CancellationToken ct = default)
    {
        var entity = product.ToEntity();
        const string sql = @"INSERT INTO Producto (Nombre, SKU, Marca, Precio, Stock) 
                             VALUES (@nombre, @sku, @marca, @precio, @stock);
                             SELECT CAST(SCOPE_IDENTITY() as int);";

        using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync(ct);
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@nombre", entity.Nombre);
        command.Parameters.AddWithValue("@sku", entity.SKU);
        command.Parameters.AddWithValue("@marca", entity.Marca ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@precio", entity.Precio);
        command.Parameters.AddWithValue("@stock", entity.Stock);

        return (int)await command.ExecuteScalarAsync(ct);
    }

    public async Task UpdateAsync(Product product, CancellationToken ct = default)
    {
        var entity = product.ToEntity();
        const string sql = @"UPDATE Producto SET Nombre = @nombre, Marca = @marca, 
                             Precio = @precio, Stock = @stock WHERE ProductoID = @id";

        using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync(ct);
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", entity.ProductoID);
        command.Parameters.AddWithValue("@nombre", entity.Nombre);
        command.Parameters.AddWithValue("@marca", entity.Marca ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@precio", entity.Precio);
        command.Parameters.AddWithValue("@stock", entity.Stock);

        await command.ExecuteNonQueryAsync(ct);
    }

    public async Task UpdateStockAsync(int productId, int newStock, CancellationToken ct = default)
    {
        const string sql = "UPDATE Producto SET Stock = @stock WHERE ProductoID = @id";

        using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync(ct);
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", productId);
        command.Parameters.AddWithValue("@stock", newStock);

        await command.ExecuteNonQueryAsync(ct);
    }

    /// <summary>
    /// Mapeo manual desde SqlDataReader para evitar reflexión.
    /// Clave para el rendimiento y compatibilidad Native AOT.
    /// </summary>
    private static ProductoEntity MapFromReader(SqlDataReader reader)
    {
        return new ProductoEntity(reader.GetInt32(0), reader.GetString(2))
        {
            Nombre = reader.GetString(1),
            Marca = reader.IsDBNull(3) ? null : reader.GetString(3),
            Precio = reader.GetDecimal(4),
            Stock = reader.GetInt32(5)
        };
    }
}
