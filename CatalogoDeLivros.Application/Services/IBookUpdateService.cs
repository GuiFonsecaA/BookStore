using System.Threading.Tasks;
using CatalogoDeLivros.Application.DTOs;

namespace CatalogoDeLivros.Application.Services
{
    public interface IBookUpdateService
    {
        Task UpdateAsync(BookDto dto);
    }
}
