using System;
using System.Collections.Generic;

namespace CatalogoDeLivros.Domain.Interfaces
{
    public interface IBookRepository
    {
        System.Threading.Tasks.Task<IEnumerable<Entities.Book>> GetAllAsync(int page, int pageSize, string filter);
        System.Threading.Tasks.Task<Entities.Book> GetByIdAsync(Guid id);
        System.Threading.Tasks.Task AddAsync(Entities.Book book);
        System.Threading.Tasks.Task UpdateAsync(Entities.Book book);
        System.Threading.Tasks.Task DeleteAsync(Guid id);
        System.Threading.Tasks.Task<IEnumerable<Entities.BookVersion>> GetVersionsAsync(Guid bookId);
    }
}
