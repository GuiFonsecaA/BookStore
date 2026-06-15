using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using CatalogoDeLivros.Application.DTOs;
using CatalogoDeLivros.Application.Services;
using CatalogoDeLivros.App.Models;
// upload service interface is in CatalogoDeLivros.Application.Services

namespace CatalogoDeLivros.App.Controllers
{
    public class BooksController : Controller
    {
        private const int PageSize = 6;
        private readonly IBookSelectService _select;
        private readonly IBookInsertService _insert;
        private readonly IBookUpdateService _update;
        private readonly IBookDeleteService _delete;
        private readonly IHttpClientFactory _http; // kept for compatibility
        private readonly IBookUploadService _uploader;
        private readonly Microsoft.Extensions.Logging.ILogger<BooksController> _logger;

        public BooksController(
            IBookSelectService select,
            IBookInsertService insert,
            IBookUpdateService update,
            IBookDeleteService delete,
            IHttpClientFactory http,
            IBookUploadService uploader)
        {
            _select = select;
            _insert = insert;
            _update = update;
            _delete = delete;
            _http = http;
            _uploader = uploader;
            _logger = Microsoft.Extensions.Logging.LoggerFactory.Create(builder => { }).CreateLogger<BooksController>();
        }

        public async Task<IActionResult> History(Guid id)
        {
            try
            {
                var client = _http.CreateClient("api");
                var resp = await client.GetAsync($"api/Books/{id}/versions");
                if (!resp.IsSuccessStatusCode)
                {
                    return StatusCode((int)resp.StatusCode);
                }
                var versions = await resp.Content.ReadFromJsonAsync<IEnumerable<BookVersionViewModel>>();
                if (versions == null) versions = System.Linq.Enumerable.Empty<BookVersionViewModel>();
                return View(versions);
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error loading history for {Id}", id);
                return StatusCode(500);
            }
        }

        public async Task<IActionResult> Versions(Guid id)
        {
            try
            {
                var client = _http.CreateClient("api");
                var resp = await client.GetAsync($"api/Books/{id}/versions");
                if (!resp.IsSuccessStatusCode)
                {
                    return StatusCode((int)resp.StatusCode);
                }
                var content = await resp.Content.ReadAsStringAsync();
                return Content(content, "application/json");
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error proxying Versions for {Id}", id);
                return StatusCode(500);
            }
        }

        public async Task<IActionResult> Index(int page = 1, string filter = null)
        {
            // request one extra item to know if there's a next page
            var items = (await _select.GetAllAsync(page, PageSize + 1, filter ?? string.Empty)).ToList();
            var hasNext = items.Count > PageSize;
            if (hasNext) items = items.Take(PageSize).ToList();
            var hasPrevious = page > 1;
            ViewData["CurrentFilter"] = filter;
            ViewData["Page"] = page;
            ViewData["HasNext"] = hasNext;
            ViewData["HasPrevious"] = hasPrevious;
            return View(items);
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Models.BookFormModel model, Microsoft.AspNetCore.Http.IFormFile coverFile)
        {
            if (!ModelState.IsValid) return View(model);
            var cover = string.Empty;
            var status = string.IsNullOrEmpty(model.Status) ? "Available" : model.Status;
            var id = model.Id == Guid.Empty ? Guid.NewGuid() : model.Id;
            var dto = new BookDto(id, model.Title, model.Description, model.Discipline, model.SeriesOrYear, model.Author, model.PublicationDate, status, cover);
            await _insert.AddAsync(dto);

            // if a file was provided upload it to blob via API and update the book
            if (coverFile != null && coverFile.Length > 0)
            {
                using var ms = new System.IO.MemoryStream();
                await coverFile.CopyToAsync(ms);
                ms.Position = 0;
                await _uploader.UploadCoverAsync(id, ms.ToArray(), coverFile.FileName);
            }

            TempData["ToastMessage"] = "Livro cadastrado com sucesso!";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            var dto = await _select.GetByIdAsync(id);
            if (dto == null) return NotFound();
            var model = new Models.BookFormModel {
                Id = dto.Id,
                Title = dto.Title,
                Description = dto.Description,
                Discipline = dto.Discipline,
                SeriesOrYear = dto.SeriesOrYear,
                Author = dto.Author,
                PublicationDate = dto.PublicationDate,
                Status = dto.Status,
                CoverUrl = dto.CoverUrl
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, Models.BookFormModel model)
        {
            if (!ModelState.IsValid)
            {
                _logger?.LogWarning("Model state invalid when editing book {Id}", id);
                return View(model);
            }

            if (model == null)
            {
                _logger?.LogWarning("Edit post received null model for id {Id}", id);
                return BadRequest();
            }

            if (model.Id != id && model.Id != Guid.Empty)
            {
                _logger?.LogWarning("Mismatch between route id {RouteId} and model id {ModelId}", id, model.Id);
                return BadRequest();
            }

            // preserve existing cover if the edited model doesn't include a cover URL
            string cover;
            if (string.IsNullOrEmpty(model.CoverUrl))
            {
                var existing = await _select.GetByIdAsync(id);
                cover = existing?.CoverUrl ?? string.Empty;
            }
            else
            {
                cover = model.CoverUrl;
            }
            var status = string.IsNullOrEmpty(model.Status) ? "Available" : model.Status;
            var dto = new BookDto(id == Guid.Empty ? model.Id : id, model.Title, model.Description, model.Discipline, model.SeriesOrYear, model.Author, model.PublicationDate, status, cover);

            _logger?.LogInformation("Updating book {Id}", dto.Id);
            await _update.UpdateAsync(dto);
            _logger?.LogInformation("Book {Id} updated", dto.Id);

            TempData["ToastMessage"] = "Livro editado com sucesso!";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(Guid id)
        {
            var dto = await _select.GetByIdAsync(id);
            if (dto == null) return NotFound();
            ViewBag.ReadOnly = true;
            var model = new Models.BookFormModel {
                Id = dto.Id,
                Title = dto.Title,
                Description = dto.Description,
                Discipline = dto.Discipline,
                SeriesOrYear = dto.SeriesOrYear,
                Author = dto.Author,
                PublicationDate = dto.PublicationDate,
                Status = dto.Status,
                CoverUrl = dto.CoverUrl
            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _delete.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> UploadCover(Guid id, Microsoft.AspNetCore.Http.IFormFile file)
        {
            if(file==null || file.Length==0) return RedirectToAction(nameof(Edit), new { id });
            using var ms = new System.IO.MemoryStream();
            await file.CopyToAsync(ms);
            await _uploader.UploadCoverAsync(id, ms.ToArray(), file.FileName);
            return RedirectToAction(nameof(Edit), new { id });
        }
    }
}

