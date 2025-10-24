using Web.Models;

public class Reservation // jedna rezervace sedadla
{
    public int Id { get; set; } 


    public int ScreeningId { get; set; } 


    public int SeatId { get; set; } 


    public string CustomerName { get; set; } = string.Empty; 


    public string CustomerEmail { get; set; } = string.Empty; 


    public byte[] RowVersion { get; set; } = Array.Empty<byte>(); // kontrola souběžných úprav (proti kolizím)


    public Screening? Screening { get; set; } 


    public Seat? Seat { get; set; } // navigace 
}