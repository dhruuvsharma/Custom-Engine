using LiteDB;

namespace TradingChart.Infrastructure.Persistence;

/// <summary>Provides access to the LiteDB embedded database.</summary>
public sealed class LiteDbContext : IDisposable
{
    private readonly LiteDatabase _db;

    /// <summary>Initialises a new <see cref="LiteDbContext"/> at the application data path.</summary>
    public LiteDbContext()
    {
        var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        var dir     = Path.Combine(appData, "TradingChart");
        Directory.CreateDirectory(dir);
        var dbPath  = Path.Combine(dir, "users.db");
        _db = new LiteDatabase(dbPath);
    }

    /// <summary>Gets a typed collection from LiteDB.</summary>
    public ILiteCollection<T> GetCollection<T>(string name) => _db.GetCollection<T>(name);

    /// <inheritdoc/>
    public void Dispose() => _db.Dispose();
}
