using Web.Models;
using Microsoft.EntityFrameworkCore;


namespace Web.Data;


public static class DbSeeder
{
    public static async Task SeedAsync(WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.MigrateAsync();


        if (!db.Movies.Any())
        {
            db.Movies.AddRange(
            new Movie { Title = "Inception", DurationMinutes = 148 },
            new Movie { Title = "Interstellar", DurationMinutes = 169 }
            );
        }


        if (!db.Auditoriums.Any())
        {
            var a1 = new Auditorium { Name = "Sál 1", Rows = 8, SeatsPerRow = 12 };
            db.Auditoriums.Add(a1);
            await db.SaveChangesAsync();


            for (int r = 1; r <= a1.Rows; r++)
                for (int n = 1; n <= a1.SeatsPerRow; n++)
                    db.Seats.Add(new Seat { AuditoriumId = a1.Id, Row = r, Number = n });
        }


        await db.SaveChangesAsync();


        if (!db.Screenings.Any())
        {
            var movie = db.Movies.First();
            var aud = db.Auditoriums.First();
            db.Screenings.Add(new Screening { MovieId = movie.Id, AuditoriumId = aud.Id, StartsAt = DateTime.UtcNow.AddHours(2) });
        }


        await db.SaveChangesAsync();
    }
}