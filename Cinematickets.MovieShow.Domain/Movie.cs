using System;
using System.ComponentModel.DataAnnotations;

namespace Cinematickets.MovieShow.Domain;

public class Movie
{
    public int Id { get; set; }
    [MaxLength(100)]
    public string Title { get; set; }
    [MaxLength(1000)]
    public string? Description { get; set; }
    public int DurationInMinutes { get; set; }
    public string PosterUrl { get; set; }
}
