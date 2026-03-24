using System.Data;
using Npgsql;

public class DbConnectionFactory
{
    private readonly string _connectionString;

    public DbConnectionFactory(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") 
            ?? throw new ArgumentNullException("Connection string is missing!");
    }

    public IDbConnection CreateConnection() => new NpgsqlConnection(_connectionString);
}