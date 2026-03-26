namespace TradingChart.Application.Interfaces.UI;

/// <summary>Persists and restores the dock panel layout.</summary>
public interface IDockLayoutService
{
    /// <summary>Saves the current layout JSON.</summary>
    Task SaveLayoutAsync(string layoutJson, CancellationToken ct = default);

    /// <summary>Loads the last saved layout JSON, or null if none exists.</summary>
    Task<string?> RestoreLastLayoutAsync(CancellationToken ct = default);

    /// <summary>Deletes the saved layout, forcing default on next restore.</summary>
    Task ResetToDefaultLayoutAsync(CancellationToken ct = default);
}
