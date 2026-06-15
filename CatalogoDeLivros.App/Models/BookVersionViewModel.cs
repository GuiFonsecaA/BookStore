using System;

namespace CatalogoDeLivros.App.Models
{
    public class BookVersionViewModel
    {
        public Guid Id { get; set; }
        public Guid BookId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Discipline { get; set; }
        public string SeriesOrYear { get; set; }
        public string Author { get; set; }
        public DateTime? PublicationDate { get; set; }
        public string Status { get; set; }
        public string CoverUrl { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
