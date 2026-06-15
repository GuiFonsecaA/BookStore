using System;
using System.Collections.Concurrent;
using System.IO;
using System.Threading.Tasks;

namespace CatalogoDeLivros.Infrastructure.Services
{
    // Simple in-memory IBlobService implementation for development/debug only.
    // Stores uploaded content (bytes + contentType) in a concurrent dictionary and returns
    // a relative API URL that can be requested by the frontend.
    public class InMemoryBlobService : IBlobService
    {
        private readonly ConcurrentDictionary<string, (byte[] Data, string ContentType)> _store = new ConcurrentDictionary<string, (byte[], string)>();

        public Task<string> UploadAsync(string container, string fileName, Stream data, string contentType)
        {
            if (container == null) throw new ArgumentNullException(nameof(container));
            if (fileName == null) throw new ArgumentNullException(nameof(fileName));
            if (data == null) throw new ArgumentNullException(nameof(data));

            using var ms = new MemoryStream();
            data.CopyTo(ms);
            var key = $"{container.TrimEnd('/')}/{fileName}";
            _store[key] = (ms.ToArray(), string.IsNullOrWhiteSpace(contentType) ? "application/octet-stream" : contentType);

            // Return a relative URL that the web app can call to retrieve the content
            var url = $"/api/blob/{Uri.EscapeDataString(container)}/{Uri.EscapeDataString(fileName)}";
            return Task.FromResult(url);
        }

        // Try to retrieve stored bytes and content type
        public bool TryGet(string container, string fileName, out byte[] data, out string contentType)
        {
            var key = $"{container.TrimEnd('/')}/{fileName}";
            if (_store.TryGetValue(key, out var tuple))
            {
                data = tuple.Data;
                contentType = tuple.ContentType;
                return true;
            }
            data = null;
            contentType = null;
            return false;
        }
    }
}
