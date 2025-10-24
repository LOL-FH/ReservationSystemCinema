using Microsoft.EntityFrameworkCore;
using Web.Data;
using Web.Models;
using Web.ViewModels;


namespace Web.Services;


public class ReservationService : IReservationService
{
    private readonly AppDbContext _db;
    public ReservationService(AppDbContext db) => _db = db;


    public async Task<ReservationResult> ReserveAsync(ReserveRequest request, CancellationToken ct = default)
    {
        if (request.SeatIds.Count == 0)
            return new(false, "Nevybral jsi žádná sedadla.");


        await using var tx = await _db.Database.BeginTransactionAsync(ct);
        try
        {
            var screening = await _db.Screenings.Include(s => s.Auditorium).FirstOrDefaultAsync(s => s.Id == request.ScreeningId, ct);
            if (screening is null)
                return new(false, "Promítání nenalezeno.");


            var alreadyTaken = await _db.Reservations
            .Where(r => r.ScreeningId == request.ScreeningId && request.SeatIds.Contains(r.SeatId))
            .Select(r => r.SeatId)
            .ToListAsync(ct);


            if (alreadyTaken.Any())
                return new(false, $"Některá sedadla jsou již rezervována: {string.Join(", ", alreadyTaken)}");


            foreach (var seatId in request.SeatIds)
            {
                _db.Reservations.Add(new Reservation
                {
                    ScreeningId = request.ScreeningId,
                    SeatId = seatId,
                    CustomerName = request.CustomerName,
                    CustomerEmail = request.CustomerEmail
                });
            }


            await _db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
            return new(true, "Rezervace proběhla úspěšně.");
        }
        catch (DbUpdateException)
        {
            await tx.RollbackAsync(ct);
            return new(false, "Kolize rezervace: sedadlo bylo mezitím obsazeno.");
        }
        catch
        {
            await tx.RollbackAsync(ct);
            throw;
        }
    }
}