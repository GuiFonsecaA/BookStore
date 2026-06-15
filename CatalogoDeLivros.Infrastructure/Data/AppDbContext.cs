using System;
using CatalogoDeLivros.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CatalogoDeLivros.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Book> Books { get; set; }
        public DbSet<BookVersion> BookVersions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Book>(b =>
            {
                b.HasKey(x => x.Id);
                b.Property(x => x.Title).IsRequired().HasMaxLength(250);
                b.HasIndex(x => x.Title);
            });

            modelBuilder.Entity<BookVersion>(v =>
            {
                v.HasKey(x => x.Id);
                v.HasOne<Book>().WithMany();
            });
        }
    }
}
