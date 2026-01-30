namespace Cinematickets.MovieShow.Storage.Contracts;

public record MovieStorageContract(
    int Id,
    string Title,
    string? Description,
    int DurationInMinutes,
    string PosterUrl
);
