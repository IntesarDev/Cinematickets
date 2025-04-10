using System;

namespace Cinematickets.MovieShow.Domain;

public class ReservedSeatsMovieShow
{
    public int Id { get; set; }
    public int MovieShowId { get; set; }
    public int SeatId { get; set; }
    public string ReservationQuoteId { get; set; }
    public Seat Seat { get; set; }
    public MovieShow MovieShow { get; set; }

}
