using System;
using Cinematickets.Shared;

namespace Cinematickets.Reservation.Service.Model;

public class ReservationQuoteModel
{ 
    public string Id { get; set; } 
    public int MovieShowId { get; set; }
    public List<int> SeatIds { get; set; } = new(); 
    public decimal TotalPrice { get; set; } 
    public List<SeatPriceDetail> SeatPrices { get; set; } = new(); 
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
public class SeatPriceDetail
{
    public int SeatId { get; set; }
    public string SeatNumber { get; set; }
    public SeatType SeatType { get; set; }
    public decimal Price { get; set; }
}