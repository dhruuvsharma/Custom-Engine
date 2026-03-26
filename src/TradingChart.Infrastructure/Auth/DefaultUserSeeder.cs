using Microsoft.Extensions.Logging;
using TradingChart.Application.Interfaces.Auth;
using TradingChart.Domain.Enums;
using TradingChart.Domain.Models;

namespace TradingChart.Infrastructure.Auth;

/// <summary>Seeds a default administrator account on first application run.</summary>
public sealed class DefaultUserSeeder
{
    private readonly IUserRepository _users;
    private readonly ILogger<DefaultUserSeeder> _logger;

    /// <summary>Initialises a new <see cref="DefaultUserSeeder"/>.</summary>
    public DefaultUserSeeder(IUserRepository users, ILogger<DefaultUserSeeder> logger)
    {
        ArgumentNullException.ThrowIfNull(users);
        ArgumentNullException.ThrowIfNull(logger);
        _users  = users;
        _logger = logger;
    }

    /// <summary>Creates the default admin account if no users exist yet.</summary>
    public async Task SeedAsync(CancellationToken ct = default)
    {
        if (await _users.AnyUserExistsAsync(ct).ConfigureAwait(false))
            return;

        var hash = BCrypt.Net.BCrypt.HashPassword("Admin123!", workFactor: 12);
        var admin = new User
        {
            UserId       = Guid.NewGuid().ToString("N"),
            Username     = "admin",
            PasswordHash = hash,
            Role         = UserRole.Admin,
            CreatedAt    = DateTimeOffset.UtcNow,
        };

        await _users.CreateUserAsync(admin, ct).ConfigureAwait(false);
        _logger.LogWarning("Default admin account created. Change password immediately.");
    }
}
