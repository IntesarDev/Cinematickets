using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

public class MovieCreateRequest
{
    [MaxLength(100)]
    public required string Title { get; set; }
    [MaxLength(1000)]
    public string? Description { get; set; }
    [Range(1,int.MaxValue, ErrorMessage ="The movie must be at least one minute long.")]
    public int DurationInMinutes { get; set; }
    public IFormFile? PosterFile { get; set; }
}
