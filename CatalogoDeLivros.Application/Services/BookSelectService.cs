using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CatalogoDeLivros.Application.DTOs;

namespace CatalogoDeLivros.Application.Services
{
    public class BookSelectService : IBookSelectService
    {
        private readonly BookService _inner;
        public BookSelectService(BookService inner) => _inner = inner;

        public Task<IEnumerable<BookDto>> GetAllAsync(int page, int pageSize, string filter) => _inner.GetAllAsync(page, pageSize, filter);
        public Task<BookDto> GetByIdAsync(Guid id) => _inner.GetByIdAsync(id);
    }
}
