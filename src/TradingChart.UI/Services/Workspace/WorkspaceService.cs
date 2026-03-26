using System.Text.Json;
using TradingChart.Application.DTOs.Workspace;
using TradingChart.Application.Interfaces.Workspace;

namespace TradingChart.UI.Services.Workspace;

/// <summary>Saves and restores named workspace snapshots as JSON files.</summary>
public sealed class WorkspaceService : IWorkspaceService
{
    private static string WorkspacesDir =>
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "TradingChart", "Workspaces");

    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    /// <inheritdoc/>
    public string? LastActiveWorkspace { get; private set; }

    /// <inheritdoc/>
    public async Task SaveWorkspaceAsync(WorkspaceDto workspace, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(workspace);
        Directory.CreateDirectory(WorkspacesDir);
        var path = Path.Combine(WorkspacesDir, $"{workspace.Name}.json");
        var json = JsonSerializer.Serialize(workspace, JsonOptions);
        await File.WriteAllTextAsync(path, json, ct).ConfigureAwait(false);
        LastActiveWorkspace = workspace.Name;
    }

    /// <inheritdoc/>
    public async Task<WorkspaceDto?> LoadWorkspaceAsync(string name, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(name);
        var path = Path.Combine(WorkspacesDir, $"{name}.json");
        if (!File.Exists(path)) return null;
        try
        {
            var json = await File.ReadAllTextAsync(path, ct).ConfigureAwait(false);
            var dto  = JsonSerializer.Deserialize<WorkspaceDto>(json, JsonOptions);
            if (dto is not null) LastActiveWorkspace = name;
            return dto;
        }
        catch
        {
            return null;
        }
    }

    /// <inheritdoc/>
    public Task DeleteWorkspaceAsync(string name, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        var path = Path.Combine(WorkspacesDir, $"{name}.json");
        if (File.Exists(path)) File.Delete(path);
        return Task.CompletedTask;
    }

    /// <inheritdoc/>
    public Task<IReadOnlyList<string>> GetWorkspaceNamesAsync(CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        Directory.CreateDirectory(WorkspacesDir);
        var names = Directory.GetFiles(WorkspacesDir, "*.json")
            .Select(p => Path.GetFileNameWithoutExtension(p)!)
            .ToList();
        return Task.FromResult<IReadOnlyList<string>>(names);
    }
}
