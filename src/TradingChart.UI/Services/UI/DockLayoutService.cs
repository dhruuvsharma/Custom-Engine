using TradingChart.Application.Interfaces.UI;

namespace TradingChart.UI.Services.UI;

/// <summary>Persists and restores the dock panel layout to disk.</summary>
public sealed class DockLayoutService : IDockLayoutService
{
    private static string LayoutPath =>
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "TradingChart", "layout.json");

    /// <inheritdoc/>
    public async Task SaveLayoutAsync(string layoutJson, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(layoutJson);
        var dir = Path.GetDirectoryName(LayoutPath)!;
        Directory.CreateDirectory(dir);
        await File.WriteAllTextAsync(LayoutPath, layoutJson, ct).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<string?> RestoreLastLayoutAsync(CancellationToken ct = default)
    {
        if (!File.Exists(LayoutPath)) return null;
        try
        {
            return await File.ReadAllTextAsync(LayoutPath, ct).ConfigureAwait(false);
        }
        catch
        {
            return null;
        }
    }

    /// <inheritdoc/>
    public Task ResetToDefaultLayoutAsync(CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        if (File.Exists(LayoutPath))
            File.Delete(LayoutPath);
        return Task.CompletedTask;
    }
}
