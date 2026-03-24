using System;

namespace RealEstateApi.Models
{
    public class MaintenanceLog
    {
        public int Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public DateTime ServiceDate { get; set; }
        public decimal Cost { get; set; }
        
        // Foreign Key to the Property table
        public int PropertyId { get; set; }
    }
}