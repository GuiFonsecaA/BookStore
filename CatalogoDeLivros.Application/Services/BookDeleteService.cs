using System;
using System.Threading.Tasks;

namespace CatalogoDeLivros.Application.Services
{
    public class BookDeleteService : IBookDeleteService
    {
        private readonly BookService _inner;
        public BookDeleteService(BookService inner) => _inner = inner;
        public Task DeleteAsync(Guid id) => _inner.DeleteAsync(id);
    }
}
