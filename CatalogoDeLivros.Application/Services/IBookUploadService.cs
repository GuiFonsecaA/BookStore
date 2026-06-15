using System;
using System.Threading.Tasks;

namespace CatalogoDeLivros.Application.Services
{
    public interface IBookUploadService
    {
        /// <summary>
        /// Uploads a cover file for the given book id. Content is raw bytes and fileName is the original filename.
        /// </summary>
        Task UploadCoverAsync(Guid id, byte[] content, string fileName);
    }
}
