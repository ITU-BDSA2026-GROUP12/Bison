namespace Bison.Infrastructure.DTOs;

public record ObservationDTO(
    int ObservationId,
    string Author,
    string Message,
    string Timestamp,
    string? PictureUrl = null,
    string? License = null,
    bool IsPinned = false,
    int? AuthorTaxonId = null
);