using TradingChart.Domain.Models;

namespace TradingChart.Application.Interfaces.Auth;

/// <summary>Persistence contract for user accounts.</summary>
public interface IUserRepository
{
    /// <summary>Finds a user by their username (case-insensitive).</summary>
    Task<User?> FindByUsernameAsync(string username, CancellationToken ct = default);

    /// <summary>Finds a user by their unique identifier.</summary>
    Task<User?> FindByIdAsync(string userId, CancellationToken ct = default);

    /// <summary>Persists a new user account.</summary>
    Task CreateUserAsync(User user, CancellationToken ct = default);

    /// <summary>Updates an existing user account.</summary>
    Task UpdateUserAsync(User user, CancellationToken ct = default);

    /// <summary>Returns true when at least one user exists in the store.</summary>
    Task<bool> AnyUserExistsAsync(CancellationToken ct = default);
}
