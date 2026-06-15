using System;
using CatalogoDeLivros.Application.DTOs;
using CatalogoDeLivros.Domain.Entities;
using CatalogoDeLivros.Domain.Interfaces;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace CatalogoDeLivros.Application.Services
{
    public class BookService
    {
        private readonly IBookRepository _repo;
        public BookService(IBookRepository repo) => _repo = repo;

        public async Task<IEnumerable<BookDto>> GetAllAsync(int page, int pageSize, string filter)
        {
            var items = await _repo.GetAllAsync(page, pageSize, filter);
            var list = new List<BookDto>();
            foreach(var it in items)
            {
                list.Add(new BookDto(it.Id, it.Title, it.Description, it.Discipline, it.SeriesOrYear, it.Author, it.PublicationDate, it.Status, it.CoverUrl));
            }
            return list;
        }

        public async Task<BookDto> GetByIdAsync(Guid id)
        {
            var it = await _repo.GetByIdAsync(id);
            if(it==null) return null;
            return new BookDto(it.Id, it.Title, it.Description, it.Discipline, it.SeriesOrYear, it.Author, it.PublicationDate, it.Status, it.CoverUrl);
        }

        public Task AddAsync(BookDto dto)
        {
            var entity = new Book { Id = dto.Id == Guid.Empty ? Guid.NewGuid() : dto.Id, Title = dto.Title, Description = dto.Description, Discipline = dto.Discipline, SeriesOrYear = dto.SeriesOrYear, Author = dto.Author, PublicationDate = dto.PublicationDate, Status = dto.Status, CoverUrl = dto.CoverUrl };
            return _repo.AddAsync(entity);
        }

        public async Task UpdateAsync(BookDto dto)
        {
            var existing = await _repo.GetByIdAsync(dto.Id);
            if(existing==null) return;
            existing.Title = dto.Title;
            existing.Description = dto.Description;
            existing.Discipline = dto.Discipline;
            existing.SeriesOrYear = dto.SeriesOrYear;
            existing.Author = dto.Author;
            existing.PublicationDate = dto.PublicationDate;
            existing.Status = dto.Status;
            existing.CoverUrl = dto.CoverUrl;
            existing.UpdatedAt = DateTime.UtcNow;
            await _repo.UpdateAsync(existing);
        }

        public Task DeleteAsync(Guid id) => _repo.DeleteAsync(id);
    }
}
