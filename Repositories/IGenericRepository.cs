public interface IGenericRepository<T> where T : class
{
    Task<IEnumerable<T>> GetAllAsync(string tableName);
    Task<T> GetByIdAsync(string tableName, int id);
    Task<int> DeleteAsync(string tableName, int id);
    // Create and Update usually require specific SQL per model, 
    // but we can pass the SQL and the object.
    Task<int> ExecuteAsync(string sql, object entity);
}