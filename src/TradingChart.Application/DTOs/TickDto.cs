using TradingChart.Domain.Enums;

namespace TradingChart.Application.DTOs;

/// <summary>Data-transfer object for tick data crossing layer boundaries.</summary>
public sealed record TickDto
{
    public required string Symbol { get; init; }
    public required decimal Price { get; init; }
    public required decimal Size { get; init; }
    public required DateTimeOffset Timestamp { get; init; }
    public required BrokerType BrokerType { get; init; }
    public bool IsBid { get; init; }
    public bool IsAsk { get; init; }
}
