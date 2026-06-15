using System;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using CatalogoDeLivros.Application.Services;
using CatalogoDeLivros.Application.DTOs;
using Microsoft.Extensions.Caching.Distributed;

namespace CatalogoDeLivros.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public partial class BooksController : ControllerBase
    {
        private readonly BookService _service;
        public BooksController(BookService service) => _service = service;

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int page =1, [FromQuery] int pageSize =6, [FromQuery] string? filter = null, [FromServices] IDistributedCache cache = null)
        {
            var key = $"books_{page}_{pageSize}_{filter}";
            if (cache != null)
            {
                var cached = await cache.GetStringAsync(key);
                if (!string.IsNullOrEmpty(cached))
                {
                    return Content(cached, "application/json");
                }
            }

            var items = await _service.GetAllAsync(page, pageSize, filter);
            var json = JsonSerializer.Serialize(items);

            if (cache != null)
            {
                await cache.SetStringAsync(key, json, new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(60) });
            }

            return Content(json, "application/json");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var dto = await _service.GetByIdAsync(id);
            if(dto==null) return NotFound();
            return Ok(dto);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] BookDto dto)
        {
            await _service.AddAsync(dto);
            return CreatedAtAction(nameof(Get), new { id = dto.Id }, dto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] BookDto dto)
        {
            await _service.UpdateAsync(dto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}
