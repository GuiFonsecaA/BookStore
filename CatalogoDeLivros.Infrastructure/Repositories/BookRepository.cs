using System;
using System.Threading.Tasks;
using CatalogoDeLivros.Domain.Entities;
using CatalogoDeLivros.Domain.Interfaces;
using CatalogoDeLivros.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Collections.Generic;

namespace CatalogoDeLivros.Infrastructure.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly AppDbContext _ctx;
        public BookRepository(AppDbContext ctx) => _ctx = ctx;

        public async Task AddAsync(Book book)
        {
            await _ctx.Books.AddAsync(book);
            await _ctx.SaveChangesAsync();
            // add version
            await _ctx.BookVersions.AddAsync(new BookVersion {
                BookId = book.Id,
                Title = book.Title,
                Description = book.Description,
                Discipline = book.Discipline,
                SeriesOrYear = book.SeriesOrYear,
                Author = book.Author,
                PublicationDate = book.PublicationDate,
                Status = book.Status,
                CoverUrl = book.CoverUrl
            });
            await _ctx.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var e = await _ctx.Books.FindAsync(id);
            if(e==null) return;
            _ctx.Books.Remove(e);
            await _ctx.SaveChangesAsync();
        }

        public async Task<IEnumerable<Book>> GetAllAsync(int page, int pageSize, string filter)
        {
            var q = _ctx.Books.AsQueryable();
            if(!string.IsNullOrWhiteSpace(filter)) q = q.Where(x => x.Title.Contains(filter) || x.Author.Contains(filter) || x.Discipline.Contains(filter));
            return await q.OrderBy(x => x.Title).Skip((page-1)*pageSize).Take(pageSize).ToListAsync();
        }

        public async Task<Book> GetByIdAsync(Guid id) => await _ctx.Books.FindAsync(id);

        public async Task<IEnumerable<BookVersion>> GetVersionsAsync(Guid bookId)
        {
            return await _ctx.BookVersions.Where(v => v.BookId == bookId).OrderByDescending(v => v.CreatedAt).ToListAsync();
        }

        public async Task UpdateAsync(Book book)
        {
            _ctx.Books.Update(book);
            await _ctx.SaveChangesAsync();
            // persist a version
            await _ctx.BookVersions.AddAsync(new BookVersion {
                BookId = book.Id,
                Title = book.Title,
                Description = book.Description,
                Discipline = book.Discipline,
                SeriesOrYear = book.SeriesOrYear,
                Author = book.Author,
                PublicationDate = book.PublicationDate,
                Status = book.Status,
                CoverUrl = book.CoverUrl
            });
            await _ctx.SaveChangesAsync();
        }
    }
}
