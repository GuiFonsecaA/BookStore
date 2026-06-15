using Moq;
using CatalogoDeLivros.Domain.Interfaces;
using CatalogoDeLivros.Application.Services;

namespace CatalogoDeLivros.Tests.Services
{
    public class BookServiceTests
    {
        [Fact]
        public async Task GetAll_CallsRepository()
        {
            var repoMock = new Mock<IBookRepository>();
            repoMock.Setup(r => r.GetAllAsync(1,6, null)).ReturnsAsync(new List<Domain.Entities.Book>());
            var svc = new BookService(repoMock.Object);
            var res = await svc.GetAllAsync(1,6,null);
            Assert.NotNull(res);
            repoMock.Verify(r => r.GetAllAsync(1,6, null), Times.Once);
        }
    }
}
