using System;

namespace Cinematickets.MovieShow.Domain;

public class MovieShow
{
    public int Id { get; set; }
    public Movie Movie { get; set; }
    public CinemaHall CinemaHall { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
}
