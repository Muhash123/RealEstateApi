using System.Collections.Generic;

namespace RealEstateApi.Models
{
    public class Property
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Address { get; set; } = string.Empty;

        // The "Many" side: One property has many maintenance logs
        // We initialize it to a new list to avoid NullReferenceExceptions
        public List<MaintenanceLog> Logs { get; set; } = new List<MaintenanceLog>();
    }
}