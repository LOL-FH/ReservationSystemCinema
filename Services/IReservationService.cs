using Web.ViewModels;

namespace Web.Services;

public interface IReservationService
{
    Task<ReservationResult> ReserveAsync(ReserveRequest request, CancellationToken ct = default);
}
