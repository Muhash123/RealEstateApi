using Microsoft.AspNetCore.Mvc;
using RealEstateApi.Models;
using RealEstateApi.Repositories;

namespace RealEstateApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PropertiesController : ControllerBase
    {
        private readonly IPropertyRepository _repository;

        public PropertiesController(IPropertyRepository repository)
        {
            _repository = repository;
        }

        // 1. GET ALL (Including One-to-Many Relationship)
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var properties = await _repository.GetPropertiesWithLogsAsync();
            return Ok(properties);
        }

        // 2. GET BY ID (Generic)
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var property = await _repository.GetByIdAsync("properties", id);
            if (property == null) return NotFound();
            return Ok(property);
        }

        // 3. CREATE (Simple Insert)
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Property property)
        {
            var sql = @"INSERT INTO properties (title, price, address) 
                        VALUES (@Title, @Price, @Address) RETURNING id";
            
            // ExecuteAsync is our generic helper
            await _repository.ExecuteAsync(sql, property);
            return StatusCode(201);
        }

        // 4. UPDATE (Simple Update)
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Property property)
        {
            property.Id = id;
            var sql = @"UPDATE properties SET title = @Title, price = @Price, 
                        address = @Address WHERE id = @Id";
            
            await _repository.ExecuteAsync(sql, property);
            return NoContent();
        }

        // 5. DELETE (Generic)
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _repository.DeleteAsync("properties", id);
            return NoContent();
        }
    }
}