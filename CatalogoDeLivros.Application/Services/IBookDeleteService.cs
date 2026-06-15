using System;
using System.Threading.Tasks;

namespace CatalogoDeLivros.Application.Services
{
    public interface IBookDeleteService
    {
        Task DeleteAsync(Guid id);
    }
}
