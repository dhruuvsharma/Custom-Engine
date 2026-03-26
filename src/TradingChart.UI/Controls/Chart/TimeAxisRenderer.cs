using System.Globalization;
using Avalonia;
using Avalonia.Media;
using TradingChart.Domain.Models;

namespace TradingChart.UI.Controls.Chart;

/// <summary>Renders the bottom time axis with time labels.</summary>
public sealed class TimeAxisRenderer
{
    private static readonly IBrush TextBrush = new SolidColorBrush(Color.Parse("#787B86"));

    /// <summary>Renders time labels along the bottom axis.</summary>
    public void Render(
        DrawingContext ctx,
        IReadOnlyList<Candle> visibleCandles,
        ChartScaleManager scale,
        double plotHeight)
    {
        if (visibleCandles.Count == 0) return;
        int labelEvery = Math.Max(1, visibleCandles.Count / 8);
        double candleW = Math.Max(1, scale.CandleWidth);
        var first = visibleCandles[0].Timestamp;
        var last  = visibleCandles[^1].Timestamp;
        var tf    = Typeface.Default;

        for (int i = 0; i < visibleCandles.Count; i += labelEvery)
        {
            double x   = i * candleW + candleW / 2.0;
            var label  = FormatTime(visibleCandles[i].Timestamp, first, last);
            var ft     = new FormattedText(label, CultureInfo.CurrentCulture,
                FlowDirection.LeftToRight, tf, 9, TextBrush);
            ctx.DrawText(ft, new Point(x - 20, plotHeight + 4));
        }
    }

    private static string FormatTime(DateTimeOffset ts, DateTimeOffset first, DateTimeOffset last)
    {
        var span = last - first;
        if (span.TotalDays >= 30) return ts.ToString("MMM d");
        if (span.TotalDays >= 1)  return ts.ToString("MM/dd");
        return ts.ToString("HH:mm");
    }
}
