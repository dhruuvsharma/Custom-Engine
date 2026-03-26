using TradingChart.Domain.Models;

namespace TradingChart.Application.Interfaces.Charting;

/// <summary>
/// Provides computed indicator data ready for rendering on the chart.
/// Implementations should be stateless and operate on the supplied candle array.
/// </summary>
public interface IIndicatorRenderer
{
    /// <summary>Indicator display name shown in the legend.</summary>
    string DisplayName { get; }

    /// <summary>Computes indicator values aligned to the candle array.</summary>
    /// <returns>Array of nullable doubles, same length as <paramref name="candles"/>.</returns>
    double?[] Compute(IReadOnlyList<Candle> candles);
}
