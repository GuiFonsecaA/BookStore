using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CatalogoDeLivros.Application.DTOs;

namespace CatalogoDeLivros.Application.Services
{
    public interface IBookSelectService
    {
        Task<IEnumerable<BookDto>> GetAllAsync(int page, int pageSize, string filter);
        Task<BookDto> GetByIdAsync(Guid id);
    }
}
