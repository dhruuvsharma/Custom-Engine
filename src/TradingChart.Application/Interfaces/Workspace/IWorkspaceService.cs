using TradingChart.Application.DTOs.Workspace;

namespace TradingChart.Application.Interfaces.Workspace;

/// <summary>Persists and restores named workspace snapshots.</summary>
public interface IWorkspaceService
{
    /// <summary>Name of the most recently loaded workspace.</summary>
    string? LastActiveWorkspace { get; }

    /// <summary>Saves the current workspace under the given name.</summary>
    Task SaveWorkspaceAsync(WorkspaceDto workspace, CancellationToken ct = default);

    /// <summary>Loads a saved workspace by name.</summary>
    Task<WorkspaceDto?> LoadWorkspaceAsync(string name, CancellationToken ct = default);

    /// <summary>Deletes a saved workspace.</summary>
    Task DeleteWorkspaceAsync(string name, CancellationToken ct = default);

    /// <summary>Returns the names of all saved workspaces.</summary>
    Task<IReadOnlyList<string>> GetWorkspaceNamesAsync(CancellationToken ct = default);
}
