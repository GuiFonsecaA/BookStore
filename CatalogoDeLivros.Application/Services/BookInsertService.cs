using System.Threading.Tasks;
using CatalogoDeLivros.Application.DTOs;

namespace CatalogoDeLivros.Application.Services
{
    public class BookInsertService : IBookInsertService
    {
        private readonly BookService _inner;
        public BookInsertService(BookService inner) => _inner = inner;
        public Task AddAsync(BookDto dto) => _inner.AddAsync(dto);
    }
}
