using System.Threading.Tasks;
using CatalogoDeLivros.Application.DTOs;

namespace CatalogoDeLivros.Application.Services
{
    public interface IBookInsertService
    {
        Task AddAsync(BookDto dto);
    }
}
