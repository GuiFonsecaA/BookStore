using System;
using Microsoft.AspNetCore.Mvc;
using CatalogoDeLivros.Application.Services;
using CatalogoDeLivros.Application.DTOs;
using CatalogoDeLivros.Infrastructure.Services;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;
using System.Threading.Tasks;
using System.IO;
using Microsoft.AspNetCore.Http;
using CatalogoDeLivros.Domain.Interfaces;

namespace CatalogoDeLivros.API.Controllers
{
    public partial class BooksController
    {
        [HttpPost("upload/{id}")]
        public async Task<IActionResult> UploadCover(Guid id, IFormFile file, [FromServices] IBlobService blob, [FromServices] IBookRepository repo, [FromServices] IDistributedCache cache)
        {
            if(file==null || file.Length==0) return BadRequest();
            var name = $"covers/{id}/{Guid.NewGuid()}_{file.FileName}";
            using var st = file.OpenReadStream();
            var url = await blob.UploadAsync("catalogo", name, st, file.ContentType);
            // If the blob implementation returned a relative API path (used by InMemoryBlobService),
            // convert it to an absolute URL using the current request so the client can load it from the API host.
            if (!string.IsNullOrEmpty(url) && url.StartsWith("/"))
            {
                var origin = $"{Request.Scheme}://{Request.Host.Value.TrimEnd('/')}";
                url = origin + url;
            }
            var book = await repo.GetByIdAsync(id);
            if(book==null) return NotFound();
            book.CoverUrl = url;
            await repo.UpdateAsync(book);
            // invalidate cache
            if (cache != null) await cache.RemoveAsync($"books_1_6_");
            return Ok(new { url });
        }

        [HttpGet("{id}/versions")]
        public async Task<IActionResult> GetVersions(Guid id, [FromServices] IBookRepository repo)
        {
            var versions = await repo.GetVersionsAsync(id);
            return Ok(versions);
        }
    }
}
