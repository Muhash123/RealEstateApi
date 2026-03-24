using Dapper;
using System.Data;

public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    private readonly DbConnectionFactory _connectionFactory;

    public GenericRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<T>> GetAllAsync(string tableName)
    {
        using var connection = _connectionFactory.CreateConnection();
        return await connection.QueryAsync<T>($"SELECT * FROM {tableName}");
    }

    public async Task<T> GetByIdAsync(string tableName, int id)
    {
        using var connection = _connectionFactory.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<T>(
            $"SELECT * FROM {tableName} WHERE id = @Id", new { Id = id });
    }

    public async Task<int> ExecuteAsync(string sql, object entity)
    {
        using var connection = _connectionFactory.CreateConnection();
        return await connection.ExecuteAsync(sql, entity);
    }

    public async Task<int> DeleteAsync(string tableName, int id)
    {
        using var connection = _connectionFactory.CreateConnection();
        return await connection.ExecuteAsync(
            $"DELETE FROM {tableName} WHERE id = @Id", new { Id = id });
    }
}