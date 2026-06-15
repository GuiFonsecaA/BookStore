using Microsoft.AspNetCore.Mvc;
using CatalogoDeLivros.Infrastructure.Services;

namespace CatalogoDeLivros.API.Controllers
{
    [ApiController]
    [Route("api/blob")]
    public class BlobController : ControllerBase
    {
        private readonly InMemoryBlobService _inmem;
        public BlobController(IBlobService blob)
        {
            // try to use concrete InMemoryBlobService when registered; otherwise null
            _inmem = blob as InMemoryBlobService;
        }

        [HttpGet("{container}/{*fileName}")]
        public IActionResult Get(string container, string fileName)
        {
            if (_inmem == null) return NotFound();
            if (string.IsNullOrEmpty(container) || string.IsNullOrEmpty(fileName)) return BadRequest();
            if (_inmem.TryGet(container, fileName, out var data, out var contentType))
            {
                return File(data, contentType);
            }
            return NotFound();
        }
    }

}
