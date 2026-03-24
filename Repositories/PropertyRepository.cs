using Dapper;
using RealEstateApi.Models;

public interface IPropertyRepository : IGenericRepository<Property>
{
    Task<IEnumerable<Property>> GetPropertiesWithLogsAsync();
}

public class PropertyRepository : GenericRepository<Property>, IPropertyRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public PropertyRepository(DbConnectionFactory connectionFactory) : base(connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<Property>> GetPropertiesWithLogsAsync()
    {
        using var connection = _connectionFactory.CreateConnection();
        var sql = @"
            SELECT p.*, l.* FROM properties p 
            LEFT JOIN maintenance_logs l ON p.id = l.property_id";

        var propertyDict = new Dictionary<int, Property>();

        await connection.QueryAsync<Property, MaintenanceLog, Property>(sql, (p, l) => {
            if (!propertyDict.TryGetValue(p.Id, out var current)) {
                current = p;
                propertyDict.Add(current.Id, current);
            }
            if (l != null) current.Logs.Add(l);
            return current;
        }, splitOn: "id");

        return propertyDict.Values;
    }
}