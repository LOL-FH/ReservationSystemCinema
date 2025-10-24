using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Web.Data;

namespace Web.Controllers;

public class ScreeningsController : Controller
{
    private readonly AppDbContext _db;  // přístup k databázi

    // Konstruktor – získá instanci AppDbContextu přes Dependency Injection
    public ScreeningsController(AppDbContext db) => _db = db;

    // GET /Screenings
    public async Task<IActionResult> Index()
    {
        // Načteme všechna promítání i s informacemi o filmu a sále
        var items = await _db.Screenings
            .Include(s => s.Movie)
            .Include(s => s.Auditorium)
            .OrderBy(s => s.StartsAt)
            .ToListAsync();

        // Vrátíme data do View (Razor šablony)
        return View(items);
    }

    // GET /Screenings/Details/{id}
    public async Task<IActionResult> Details(int id)
    {
        // Najdeme konkrétní promítání podle ID
        var screening = await _db.Screenings
            .Include(s => s.Movie)
            .Include(s => s.Auditorium)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (screening is null)
            return NotFound();  // Pokud neexistuje, vrátíme 404

        // Seznam už obsazených sedadel pro toto promítání
        var taken = await _db.Reservations
            .Where(r => r.ScreeningId == id)
            .Select(r => r.SeatId)
            .ToListAsync();

        // Všechny sedačky daného sálu
        var seats = await _db.Seats
            .Where(x => x.AuditoriumId == screening.AuditoriumId)
            .ToListAsync();

        // Předáme data do View přes ViewBag
        ViewBag.TakenSeats = taken;
        ViewBag.Seats = seats;

        return View(screening);
    }
}
