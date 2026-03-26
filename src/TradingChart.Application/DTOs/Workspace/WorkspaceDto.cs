namespace TradingChart.Application.DTOs.Workspace;

/// <summary>Snapshot of a named workspace configuration.</summary>
public sealed record WorkspaceDto
{
    /// <summary>Unique workspace name.</summary>
    public required string Name { get; init; }

    /// <summary>UTC timestamp when this snapshot was saved.</summary>
    public required DateTimeOffset SavedAt { get; init; }

    /// <summary>Serialised dock layout JSON.</summary>
    public string DockLayoutJson { get; init; } = string.Empty;

    /// <summary>Symbols on the watchlist at the time of save.</summary>
    public IReadOnlyList<string> WatchlistSymbols { get; init; } = [];

    /// <summary>Open chart documents at the time of save.</summary>
    public IReadOnlyList<OpenDocumentDto> OpenDocuments { get; init; } = [];
}

/// <summary>Describes a single open chart document within a workspace.</summary>
public sealed record OpenDocumentDto(string Symbol, string Timeframe);
