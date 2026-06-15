using System.Net.Http.Headers;
using CatalogoDeLivros.Application.Services;

namespace CatalogoDeLivros.App.Services
{
    public class BookUploadService : IBookUploadService
    {
        private readonly IHttpClientFactory _http;
        public BookUploadService(IHttpClientFactory http) => _http = http;

        public async Task UploadCoverAsync(Guid id, byte[] content, string fileName)
        {
            var client = _http.CreateClient("api");
            using var ms = new System.IO.MemoryStream(content);
            using var multipart = new MultipartFormDataContent();
            var streamContent = new StreamContent(ms);
            streamContent.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
            multipart.Add(streamContent, "file", fileName);
            var resp = await client.PostAsync($"api/Books/upload/{id}", multipart);
            resp.EnsureSuccessStatusCode();
        }
    }
}
