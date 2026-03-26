using Avalonia;
using Avalonia.Media;
using TradingChart.Domain.Models;

namespace TradingChart.UI.Controls.Chart;

/// <summary>Renders OHLCV candle bodies and wicks onto a DrawingContext.</summary>
public sealed class CandlestickRenderer
{
    private static readonly IBrush BullBrush    = new SolidColorBrush(Color.Parse("#26A69A"));
    private static readonly IBrush BearBrush    = new SolidColorBrush(Color.Parse("#EF5350"));
    private static readonly IBrush NeutralBrush = new SolidColorBrush(Color.Parse("#787B86"));
    private static readonly Pen    WickBull     = new(BullBrush,    1);
    private static readonly Pen    WickBear     = new(BearBrush,    1);
    private static readonly Pen    WickNeutral  = new(NeutralBrush, 1);

    /// <summary>
    /// Renders all visible candles plus the live partial candle.
    /// </summary>
    public void Render(
        DrawingContext ctx,
        IReadOnlyList<Candle> visibleCandles,
        Candle? liveCandle,
        ChartScaleManager scale,
        double plotWidth,
        double plotHeight)
    {
        if (visibleCandles.Count == 0) return;
        double candleW = Math.Max(1, scale.CandleWidth);
        const double margin = 0.15;
        double bodyW = Math.Max(1, candleW * (1.0 - margin * 2));

        for (int i = 0; i < visibleCandles.Count; i++)
            RenderCandle(ctx, visibleCandles[i], i, candleW, bodyW, margin, scale, plotHeight);

        if (liveCandle is not null)
            RenderCandle(ctx, liveCandle, visibleCandles.Count, candleW, bodyW, margin, scale, plotHeight);
    }

    private static void RenderCandle(
        DrawingContext ctx, Candle c, int i,
        double candleW, double bodyW, double margin,
        ChartScaleManager scale, double plotHeight)
    {
        double range = scale.PriceMax - scale.PriceMin;
        if (range <= 0) return;

        double ToY(double price) => plotHeight - (price - scale.PriceMin) / range * plotHeight;

        bool bull  = c.IsBullish;
        bool doji  = c.Open == c.Close;
        var brush  = doji ? NeutralBrush : (bull ? BullBrush : BearBrush);
        var wick   = doji ? WickNeutral  : (bull ? WickBull  : WickBear);

        double x     = i * candleW;
        double xMid  = x + candleW / 2.0;
        double yO    = ToY((double)c.Open);
        double yC    = ToY((double)c.Close);
        double yH    = ToY((double)c.High);
        double yL    = ToY((double)c.Low);

        double bodyTop    = Math.Min(yO, yC);
        double bodyBottom = Math.Max(yO, yC);
        double bodyHeight = Math.Max(1, bodyBottom - bodyTop);

        // Wick lines
        ctx.DrawLine(wick, new Point(xMid, yH), new Point(xMid, bodyTop));
        ctx.DrawLine(wick, new Point(xMid, bodyBottom), new Point(xMid, yL));

        // Body — skip fill if extremely narrow (OHLC bar mode)
        if (candleW >= 3)
        {
            double bodyX = x + candleW * margin;
            ctx.FillRectangle(brush, new Rect(bodyX, bodyTop, bodyW, bodyHeight));
        }
    }
}
