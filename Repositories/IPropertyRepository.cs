using RealEstateApi.Models;

namespace RealEstateApi.Repositories
{
    public interface IPropertyRepository : IGenericRepository<Property>
    {
        Task<IEnumerable<Property>> GetPropertiesWithLogsAsync();
    }
}