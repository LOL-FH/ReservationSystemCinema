using Microsoft.EntityFrameworkCore; // knihovna pro práci s EF Core
using Web.Models; // import modelů


namespace Web.Data; // jmenný prostor pro data


public class AppDbContext : DbContext // hlavní třída pro přístup k databázi
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { } // konstruktor, přijímá konfiguraci


    // Tabulky v databázi (DbSet = kolekce objektů)
    public DbSet<Movie> Movies => Set<Movie>();
    public DbSet<Auditorium> Auditoriums => Set<Auditorium>();
    public DbSet<Seat> Seats => Set<Seat>();
    public DbSet<Screening> Screenings => Set<Screening>();
    public DbSet<Reservation> Reservations => Set<Reservation>();


    // Nastavení databázového modelu (např. unikátní klíče)
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder); // zavolá výchozí konfiguraci EF Core


        // Každé sedadlo v sále musí být unikátní podle řady a čísla
        modelBuilder.Entity<Seat>()
        .HasIndex(s => new { s.AuditoriumId, s.Row, s.Number }) // kombinovaný index
        .IsUnique(); // musí být jedinečný


        // Každá rezervace může existovat jen jednou pro konkrétní sedadlo a promítání
        modelBuilder.Entity<Reservation>()
        .HasIndex(r => new { r.ScreeningId, r.SeatId })
        .IsUnique();


        // RowVersion bude sloužit jako kontrola verzí (proti kolizím při ukládání)
        modelBuilder.Entity<Reservation>()
        .Property(r => r.RowVersion)
        .IsRowVersion();
    }
}