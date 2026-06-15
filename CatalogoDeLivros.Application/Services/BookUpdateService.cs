using System.Threading.Tasks;
using CatalogoDeLivros.Application.DTOs;

namespace CatalogoDeLivros.Application.Services
{
    public class BookUpdateService : IBookUpdateService
    {
        private readonly BookService _inner;
        public BookUpdateService(BookService inner) => _inner = inner;
        public Task UpdateAsync(BookDto dto) => _inner.UpdateAsync(dto);
    }
}
