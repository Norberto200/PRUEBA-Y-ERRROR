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
/// Implementación avanzada del repositorio de ventas optimizada para Native AOT.
/// Utiliza ADO.NET puro para evitar reflexión y gestiona la carga jerárquica de forma eficiente.
/// </summary>
public sealed class SaleRepositoryImpl(
    IDbConnectionFactory connectionFactory,
    IProductRepository productRepository) : ISaleRepository
{
    public async IAsyncEnumerable<Sale> GetAllAsync([EnumeratorCancellation] CancellationToken ct = default)
    {
        using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync(ct);
        
        // Obtenemos todos los encabezados
        const string sqlHeaders = "SELECT VentaID, Folio, FechaVenta, TotalArticulos, TotalVenta, Estatus FROM Venta ORDER BY FechaVenta DESC";
        var headers = new List<VentaEntity>();
        
        using (var cmd = new SqlCommand(sqlHeaders, connection))
        using (var reader = await cmd.ExecuteReaderAsync(ct))
        {
            while (await reader.ReadAsync(ct))
            {
                headers.Add(MapVentaFromReader(reader));
            }
        }

        // Cargamos todos los detalles en una sola consulta para evitar N+1
        const string sqlDetails = "SELECT DetalleID, VentaID, ProductoID, PrecioUnitario, Cantidad, TotalDetalle FROM DetalleVenta";
        var detailsLookup = new Dictionary<int, List<DetalleVentaEntity>>();
        
        using (var cmd = new SqlCommand(sqlDetails, connection))
        using (var reader = await cmd.ExecuteReaderAsync(ct))
        {
            while (await reader.ReadAsync(ct))
            {
                var detail = MapDetalleFromReader(reader);
                if (!detailsLookup.TryGetValue(detail.VentaID, out var list))
                {
                    list = [];
                    detailsLookup[detail.VentaID] = list;
                }
                list.Add(detail);
            }
        }

        // Cargamos los productos necesarios para el mapeo de dominio
        var allProducts = new Dictionary<int, Product>();
        await foreach (var p in productRepository.GetAllAsync(ct))
        {
            allProducts[p.ProductID] = p;
        }

        // Construimos y emitimos los agregados
        foreach (var header in headers)
        {
            var details = detailsLookup.GetValueOrDefault(header.VentaID) ?? [];
            yield return header.ToDomain(details, allProducts);
        }
    }

    public async Task<Sale?> GetByIdAsync(int saleId, CancellationToken ct = default)
    {
        using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync(ct);
        
        VentaEntity? headerEntity = null;
        const string sqlHeader = "SELECT VentaID, Folio, FechaVenta, TotalArticulos, TotalVenta, Estatus FROM Venta WHERE VentaID = @id";
        
        using (var cmd = new SqlCommand(sqlHeader, connection))
        {
            cmd.Parameters.AddWithValue("@id", saleId);
            using var reader = await cmd.ExecuteReaderAsync(ct);
            if (await reader.ReadAsync(ct))
                headerEntity = MapVentaFromReader(reader);
        }

        if (headerEntity == null) return null;

        var detailEntities = new List<DetalleVentaEntity>();
        const string sqlDetails = "SELECT DetalleID, VentaID, ProductoID, PrecioUnitario, Cantidad, TotalDetalle FROM DetalleVenta WHERE VentaID = @id";
        
        using (var cmd = new SqlCommand(sqlDetails, connection))
        {
            cmd.Parameters.AddWithValue("@id", saleId);
            using var reader = await cmd.ExecuteReaderAsync(ct);
            while (await reader.ReadAsync(ct))
                detailEntities.Add(MapDetalleFromReader(reader));
        }

        var productIds = detailEntities.Select(d => d.ProductoID).Distinct();
        var products = new Dictionary<int, Product>();
        foreach (var id in productIds)
        {
            var p = await productRepository.GetByIdAsync(id, ct);
            if (p != null) products[id] = p;
        }

        return headerEntity.ToDomain(detailEntities, products);
    }

    public async Task<IEnumerable<Sale>> FindAsync(SaleFilter filter, CancellationToken ct = default)
    {
        // Implementación simplificada para el alcance del seeder/demo
        var results = new List<Sale>();
        await foreach (var sale in GetAllAsync(ct))
        {
            if (!string.IsNullOrEmpty(filter.Folio) && !sale.Folio.Contains(filter.Folio)) continue;
            if (filter.Status.HasValue && sale.Status != filter.Status.Value) continue;
            results.Add(sale);
        }
        return results;
    }

    public async Task<Sale> AddAsync(Sale sale, CancellationToken ct = default)
    {
        using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync(ct);
        using var transaction = connection.BeginTransaction();

        try
        {
            var (header, details) = sale.ToPersistence();

            const string sqlHeader = @"INSERT INTO Venta (Folio, FechaVenta, TotalArticulos, TotalVenta, Estatus) 
                                       VALUES (@folio, @fecha, @articulos, @total, @estatus);
                                       SELECT CAST(SCOPE_IDENTITY() as int);";

            int newId;
            using (var cmd = new SqlCommand(sqlHeader, connection, transaction))
            {
                cmd.Parameters.AddWithValue("@folio", header.Folio);
                cmd.Parameters.AddWithValue("@fecha", header.FechaVenta);
                cmd.Parameters.AddWithValue("@articulos", header.TotalArticulos);
                cmd.Parameters.AddWithValue("@total", header.TotalVenta);
                cmd.Parameters.AddWithValue("@estatus", header.Estatus);
                newId = (int)await cmd.ExecuteScalarAsync(ct);
            }

            const string sqlDetail = @"INSERT INTO DetalleVenta (VentaID, ProductoID, PrecioUnitario, Cantidad, TotalDetalle) 
                                       VALUES (@ventaId, @prodId, @precio, @qty, @total)";

            foreach (var detail in details)
            {
                using var cmd = new SqlCommand(sqlDetail, connection, transaction);
                cmd.Parameters.AddWithValue("@ventaId", newId);
                cmd.Parameters.AddWithValue("@prodId", detail.ProductoID);
                cmd.Parameters.AddWithValue("@precio", detail.PrecioUnitario);
                cmd.Parameters.AddWithValue("@qty", detail.Cantidad);
                cmd.Parameters.AddWithValue("@total", detail.TotalDetalle);
                await cmd.ExecuteNonQueryAsync(ct);
            }

            transaction.Commit();
            return (await GetByIdAsync(newId, ct))!;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public async Task UpdateAsync(Sale sale, CancellationToken ct = default)
    {
        using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync(ct);
        using var transaction = connection.BeginTransaction();

        try
        {
            var (header, _) = sale.ToPersistence();
            const string sql = "UPDATE Venta SET Estatus = @estatus WHERE VentaID = @id";

            using (var cmd = new SqlCommand(sql, connection, transaction))
            {
                cmd.Parameters.AddWithValue("@estatus", header.Estatus);
                cmd.Parameters.AddWithValue("@id", header.VentaID);
                await cmd.ExecuteNonQueryAsync(ct);
            }

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    private static VentaEntity MapVentaFromReader(SqlDataReader reader)
    {
        return new VentaEntity(reader.GetInt32(0), reader.GetString(1))
        {
            FechaVenta = reader.GetDateTime(2),
            TotalArticulos = reader.GetInt32(3),
            TotalVenta = reader.GetDecimal(4),
            Estatus = reader.GetByte(5)
        };
    }

    private static DetalleVentaEntity MapDetalleFromReader(SqlDataReader reader)
    {
        return new DetalleVentaEntity(reader.GetInt32(0), reader.GetInt32(1), reader.GetInt32(2))
        {
            PrecioUnitario = reader.GetDecimal(3),
            Cantidad = reader.GetInt32(4),
            TotalDetalle = reader.GetDecimal(5)
        };
    }
}
