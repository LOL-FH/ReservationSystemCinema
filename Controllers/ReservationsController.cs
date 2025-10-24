using Microsoft.AspNetCore.Mvc;
using Web.Services;
using Web.ViewModels;

namespace Web.Controllers;

public class ReservationsController : Controller
{
    private readonly IReservationService _service;  // služba pro práci s rezervacemi

    // Konstruktor – získá ReservationService přes Dependency Injection
    public ReservationsController(IReservationService service) => _service = service;

    // POST /Reservations/Create
    [HttpPost]
    public async Task<IActionResult> Create([FromForm] ReserveRequest request)
    {
        // Zavoláme službu, která provede rezervaci
        var result = await _service.ReserveAsync(request);

        // Uložíme zprávu do TempData (přetrvá do dalšího požadavku)
        TempData["Flash"] = result.Message;

        // Vrátíme uživatele zpět na detail promítání
        return RedirectToAction("Details", "Screenings", new { id = request.ScreeningId });
    }
}
