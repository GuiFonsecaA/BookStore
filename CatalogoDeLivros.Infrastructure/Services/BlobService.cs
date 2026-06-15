using System;
using System.IO;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;

namespace CatalogoDeLivros.Infrastructure.Services
{
    public interface IBlobService
    {
        Task<string> UploadAsync(string container, string fileName, Stream data, string contentType);
    }

    public class BlobService : IBlobService
    {
        private readonly BlobServiceClient _client;
        public BlobService(BlobServiceClient client)
        {
            _client = client ?? throw new ArgumentNullException(nameof(client));
        }

        public async Task<string> UploadAsync(string container, string fileName, Stream data, string contentType)
        {
            var cont = _client.GetBlobContainerClient(container);
            await cont.CreateIfNotExistsAsync(PublicAccessType.Blob);
            var blob = cont.GetBlobClient(fileName);
            await blob.UploadAsync(data, new BlobHttpHeaders{ ContentType = contentType });
            return blob.Uri.ToString();
        }
    }
}
