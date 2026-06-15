using Moq;
using CatalogoDeLivros.Application.Services;
using CatalogoDeLivros.Domain.Interfaces;
using CatalogoDeLivros.Domain.Entities;
using CatalogoDeLivros.Application.DTOs;

namespace CatalogoDeLivros.Tests.Services
{
    public class BookServiceAdditionalTests
    {
        [Fact]
        public async Task GetAllAsync_MapsToDto()
        {
            var repo = new Mock<IBookRepository>();
            repo.Setup(r => r.GetAllAsync(1, 6, null)).ReturnsAsync(new List<Book> {
                new Book { Id = Guid.NewGuid(), Title = "T1", Author = "A1" }
            } as IEnumerable<Book>);
            var svc = new BookService(repo.Object);
            var res = await svc.GetAllAsync(1,6,null);
            Assert.Single(res);
            Assert.Equal("T1", ((List<BookDto>)res)[0].Title);
        }

        [Fact]
        public async Task AddAsync_CallsRepository()
        {
            var repo = new Mock<IBookRepository>();
            repo.Setup(r => r.AddAsync(It.IsAny<Book>())).Returns(Task.CompletedTask).Verifiable();
            var svc = new BookService(repo.Object);
            var dto = new BookDto(Guid.Empty, "T1", null, null, null, "A1", default, null, null);
            await svc.AddAsync(dto);
            repo.Verify(r => r.AddAsync(It.Is<Book>(b => b.Title == "T1")), Times.Once);
        }
    }
}
