using System;

namespace CatalogoDeLivros.Domain.Entities
{
    public class Book
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; }
        public string Description { get; set; }
        public string Discipline { get; set; }
        public string SeriesOrYear { get; set; }
        public string Author { get; set; }
        public DateTime? PublicationDate { get; set; }
        public string Status { get; set; }
        public string CoverUrl { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
