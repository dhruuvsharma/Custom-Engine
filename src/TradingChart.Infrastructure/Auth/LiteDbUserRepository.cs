using LiteDB;
using TradingChart.Application.Interfaces.Auth;
using TradingChart.Domain.Enums;
using TradingChart.Domain.Models;
using TradingChart.Infrastructure.Persistence;

namespace TradingChart.Infrastructure.Auth;

/// <summary>LiteDB-backed user account repository.</summary>
public sealed class LiteDbUserRepository : IUserRepository
{
    private const string CollectionName = "users";

    private readonly ILiteCollection<UserDocument> _col;

    /// <summary>Initialises a new <see cref="LiteDbUserRepository"/>.</summary>
    public LiteDbUserRepository(LiteDbContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        _col = context.GetCollection<UserDocument>(CollectionName);
        _col.EnsureIndex(x => x.Username);
    }

    /// <inheritdoc/>
    public Task<User?> FindByUsernameAsync(string username, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        var doc  = _col.FindOne(x => x.Username.ToLower() == username.ToLower());
        return Task.FromResult(doc is null ? null : ToUser(doc));
    }

    /// <inheritdoc/>
    public Task<User?> FindByIdAsync(string userId, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        var doc = _col.FindOne(x => x.UserId == userId);
        return Task.FromResult(doc is null ? null : ToUser(doc));
    }

    /// <inheritdoc/>
    public Task CreateUserAsync(User user, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        _col.Insert(ToDocument(user));
        return Task.CompletedTask;
    }

    /// <inheritdoc/>
    public Task UpdateUserAsync(User user, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        _col.Update(ToDocument(user));
        return Task.CompletedTask;
    }

    /// <inheritdoc/>
    public Task<bool> AnyUserExistsAsync(CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        return Task.FromResult(_col.Count() > 0);
    }

    private static User ToUser(UserDocument doc) => new()
    {
        UserId       = doc.UserId,
        Username     = doc.Username,
        PasswordHash = doc.PasswordHash,
        Role         = Enum.Parse<UserRole>(doc.Role),
        CreatedAt    = doc.CreatedAt,
        IsLocked     = doc.IsLocked,
    };

    private static UserDocument ToDocument(User user) => new()
    {
        UserId       = user.UserId,
        Username     = user.Username,
        PasswordHash = user.PasswordHash,
        Role         = user.Role.ToString(),
        CreatedAt    = user.CreatedAt,
        IsLocked     = user.IsLocked,
    };

    private sealed class UserDocument
    {
        [BsonId] public string UserId { get; set; } = string.Empty;
        public string Username     { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Role         { get; set; } = string.Empty;
        public DateTimeOffset CreatedAt { get; set; }
        public bool IsLocked       { get; set; }
    }
}
