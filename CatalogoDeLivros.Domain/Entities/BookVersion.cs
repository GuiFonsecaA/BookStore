using System;

namespace CatalogoDeLivros.Domain.Entities
{
    public class BookVersion
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid BookId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Discipline { get; set; }
        public string SeriesOrYear { get; set; }
        public string Author { get; set; }
        public DateTime? PublicationDate { get; set; }
        public string Status { get; set; }
        public string CoverUrl { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
