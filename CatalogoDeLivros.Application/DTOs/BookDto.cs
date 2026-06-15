using System;

namespace CatalogoDeLivros.Application.DTOs
{
    public record BookDto(
        Guid Id,
        string Title,
        string Description,
        string Discipline,
        string SeriesOrYear,
        string Author,
        DateTime? PublicationDate,
        string Status,
        string CoverUrl
    );
}
