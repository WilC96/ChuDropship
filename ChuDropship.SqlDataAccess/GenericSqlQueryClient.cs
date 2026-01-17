using Serilog;
using System.Data.SqlClient;

namespace ChuDropship.SqlDataAccess;

public interface IGenericSqlQueryClient
{
    ValueTask<T?> GetSingleAsync<T>(
        string? connectionString,
        string query,
        Func<SqlDataReader, T> mapFunction,
        CancellationToken ct);

    ValueTask<List<T>> GetListAsync<T>(
        string? connectionString,
        string query,
        Func<SqlDataReader, T> mapFunction,
        CancellationToken ct);

    ValueTask<bool> UpsertAsyncAsync(
        string? connectionString,
        string query,
        CancellationToken ct);
}

public sealed class GenericSqlQueryClient : IGenericSqlQueryClient
{
    public async ValueTask<T?> GetSingleAsync<T>(
        string? connectionString,
        string query,
        Func<SqlDataReader, T> mapFunction,
        CancellationToken ct)
    {
        if (string.IsNullOrEmpty(connectionString))
        {
            Log.Warning($"{nameof(GetSingleAsync)}: Connection string is not configured.");
            return default;
        }

        try
        {
            using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync(ct);

            using var command = new SqlCommand(query, connection);
            using var reader = await command.ExecuteReaderAsync(ct);

            return await reader.ReadAsync(ct) ? mapFunction(reader) : default;
        }
        catch (Exception ex)
        {
            Log.Warning($"{nameof(GetSingleAsync)} Errored. {ex}");
            return default;
        }
    }

    public async ValueTask<List<T>> GetListAsync<T>(
        string? connectionString,
        string query,
        Func<SqlDataReader, T> mapFunction,
        CancellationToken ct)
    {
        var result = new List<T>();

        if (string.IsNullOrEmpty(connectionString))
        {
            Log.Warning($"{nameof(GetListAsync)}: Connection string is not configured.");
            return result;
        }

        try
        {
            using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync(ct);

            using var command = new SqlCommand(query, connection);
            using var reader = await command.ExecuteReaderAsync(ct);

            while (await reader.ReadAsync(ct))
            {
                result.Add(mapFunction(reader));
            }
        }
        catch (Exception ex)
        {
            Log.Warning($"{nameof(GetListAsync)} Errored. {ex}");
        }

        return result;
    }

    public async ValueTask<bool> UpsertAsyncAsync(
        string? connectionString,
        string query,
        CancellationToken ct)
    {
        if (string.IsNullOrEmpty(connectionString))
        {
            Log.Warning($"{nameof(UpsertAsyncAsync)}: Connection string is not configured.");
            return false;
        }

        try
        {
            using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync(ct);

            using var command = new SqlCommand(query, connection);
            await command.ExecuteNonQueryAsync(ct);

            return true;
        }
        catch (Exception ex)
        {
            Log.Warning($"{nameof(UpsertAsyncAsync)} Errored. {ex}");
            throw;
        }
    }
}