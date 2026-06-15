using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Xunit;
using CatalogoDeLivros.Infrastructure.Data;
using CatalogoDeLivros.Infrastructure.Repositories;
using CatalogoDeLivros.Domain.Entities;

namespace CatalogoDeLivros.Tests.Repositories
{
    public class BookRepositoryTests
    {
        private AppDbContext CreateContext(string dbName)
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: dbName)
                .Options;
            return new AppDbContext(options);
        }

        [Fact]
        public async Task AddAsync_CreatesBookAndVersion()
        {
            var ctx = CreateContext("AddAsync_CreatesBookAndVersion");
            var repo = new BookRepository(ctx);
            var book = new Book { Id = Guid.NewGuid(), Title = "T1", Author = "A1", Discipline = "D1", Description = "Desc" };
            await repo.AddAsync(book);
            var loaded = await ctx.Books.FindAsync(book.Id);
            Assert.NotNull(loaded);
            var versions = ctx.BookVersions.Where(v => v.BookId == book.Id).ToList();
            Assert.Single(versions);
            Assert.Equal("T1", versions[0].Title);
        }

        [Fact]
        public async Task UpdateAsync_AddsVersion()
        {
            var ctx = CreateContext("UpdateAsync_AddsVersion");
            var repo = new BookRepository(ctx);
            var book = new Book { Id = Guid.NewGuid(), Title = "T1", Author = "A1", Discipline = "D1", Description = "Desc" };
            await repo.AddAsync(book);
            book.Title = "T2";
            await repo.UpdateAsync(book);
            var versions = ctx.BookVersions.Where(v => v.BookId == book.Id).ToList();
            Assert.Equal(2, versions.Count); // one for add, one for update
            Assert.Equal("T2", versions.Last().Title);
        }

        [Fact]
        public async Task GetAllAsync_PaginationAndFilter_Works()
        {
            var ctx = CreateContext("GetAll_Pagination");
            var repo = new BookRepository(ctx);
            for (int i = 1; i <= 10; i++)
            {
                await repo.AddAsync(new Book { Id = Guid.NewGuid(), Title = "Title" + i, Author = "Author" + i, Discipline = i % 2 == 0 ? "Even" : "Odd" });
            }
            var page1 = (await repo.GetAllAsync(1, 6, null)).ToList();
            var page2 = (await repo.GetAllAsync(2, 6, null)).ToList();
            Assert.Equal(6, page1.Count);
            Assert.Equal(4, page2.Count);
            var filtered = (await repo.GetAllAsync(1, 10, "Even")).ToList();
            Assert.True(filtered.All(b => b.Discipline == "Even"));
        }
    }
}
