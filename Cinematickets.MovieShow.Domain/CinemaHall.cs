using System;
using System.ComponentModel.DataAnnotations;

namespace Cinematickets.MovieShow.Domain;

public class CinemaHall
{
    public int Id { get; set; }
    [MaxLength(1)]
    public string Name { get; set; }
    public int Capacity { get; set; }

}
