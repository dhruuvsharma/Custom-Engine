using TradingChart.Domain.Enums;

namespace TradingChart.Application.DTOs;

/// <summary>Data-transfer object for a generated trading signal.</summary>
public sealed record SignalDto
{
    public required Guid SignalId { get; init; }
    public required string Symbol { get; init; }
    public required SignalDirection Direction { get; init; }
    public required DateTimeOffset Timestamp { get; init; }
    public required Timeframe Timeframe { get; init; }
    public required int Strength { get; init; }
    public required string Source { get; init; }
    public IReadOnlyDictionary<string, object> Metadata { get; init; } = new Dictionary<string, object>();
}
