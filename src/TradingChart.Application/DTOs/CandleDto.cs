using TradingChart.Domain.Enums;

namespace TradingChart.Application.DTOs;

/// <summary>Data-transfer object for candle data crossing layer boundaries.</summary>
public sealed record CandleDto
{
    public required string Symbol { get; init; }
    public required decimal Open { get; init; }
    public required decimal High { get; init; }
    public required decimal Low { get; init; }
    public required decimal Close { get; init; }
    public required decimal Volume { get; init; }
    public decimal BuyVolume { get; init; }
    public decimal SellVolume { get; init; }
    public required DateTimeOffset Timestamp { get; init; }
    public required Timeframe Timeframe { get; init; }
    public required BrokerType BrokerType { get; init; }
    public bool IsPartial { get; init; }
}
