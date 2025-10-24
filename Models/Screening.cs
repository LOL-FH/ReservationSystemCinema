namespace Web.Models;


public class Screening // jedno promítání filmu
{
    public int Id { get; set; } 


    public int MovieId { get; set; } 


    public int AuditoriumId { get; set; } 


    public DateTime StartsAt { get; set; } 


    public Movie? Movie { get; set; } 


    public Auditorium? Auditorium { get; set; } 


    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>(); // všechny rezervace pro toto promítání
}