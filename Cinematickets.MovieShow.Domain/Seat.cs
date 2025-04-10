using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using Cinematickets.Shared;

namespace Cinematickets.MovieShow.Domain;


[Index(nameof(CinemaHallId), nameof(SeatNumber), IsUnique = true)]
public class Seat
{
    public int Id { get; set; }
    public int CinemaHallId { get; set; } 
    public CinemaHall CinemaHall { get; set; }
    [MaxLength(5)]
    public string SeatNumber { get; set; }
    public SeatType SeatType { get; set; }
}
