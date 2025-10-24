namespace Web.ViewModels;

public class ReserveRequest
{
    public int ScreeningId { get; set; }
    public List<int> SeatIds { get; set; } = new();
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
}

public record ReservationResult(bool Success, string Message);
