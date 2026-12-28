using Hotel.Infrastructure.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Hotel.Tests.Commun;

/// <summary>Base SQLite en mémoire, neuve à chaque test.</summary>
public sealed class TestDb : IDisposable
{
    private readonly SqliteConnection _connexion = new("DataSource=:memory:");

    public TestDb()
    {
        _connexion.Open();
        using var db = CreerContexte();
        db.Database.EnsureCreated();
    }

    public HotelDbContext CreerContexte()
        => new(new DbContextOptionsBuilder<HotelDbContext>().UseSqlite(_connexion).Options);

    public void Dispose() => _connexion.Dispose();
}
