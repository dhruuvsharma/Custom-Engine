using TradingChart.Domain.Models;

namespace TradingChart.UI.Controls.Chart;

/// <summary>
/// Manages the viewport state for chart rendering: zoom, pan, visible range, and scale mapping.
/// </summary>
public sealed class ChartScaleManager
{
    private int _totalCandleCount;

    /// <summary>Index of the first visible candle in the source list.</summary>
    public int ViewportStartIndex { get; private set; }

    /// <summary>Index of the last visible candle in the source list.</summary>
    public int ViewportEndIndex { get; private set; }

    /// <summary>Number of candles currently visible.</summary>
    public int VisibleCandleCount => Math.Max(1, ViewportEndIndex - ViewportStartIndex);

    /// <summary>Pixels allocated per candle slot.</summary>
    public double CandleWidth { get; set; } = 8.0;

    /// <summary>Bottom of the visible price range.</summary>
    public double PriceMin { get; private set; }

    /// <summary>Top of the visible price range.</summary>
    public double PriceMax { get; private set; }

    /// <summary>Current zoom multiplier (1.0 = default).</summary>
    public double ZoomLevel { get; private set; } = 1.0;

    /// <summary>Number of candles panned from the right edge (0 = latest).</summary>
    public int PanOffset { get; set; }

    /// <summary>True when Y-axis follows data automatically.</summary>
    public bool AutoScaleY { get; set; } = true;

    /// <summary>Raised when any scale property changes (triggers re-render).</summary>
    public event Action? Changed;

    /// <summary>Fits the viewport to show the given number of candles from the right edge.</summary>
    public void FitToData(int totalCandleCount, double chartWidth, int defaultVisible = 100)
    {
        _totalCandleCount = Math.Max(0, totalCandleCount);
        var visible = Math.Clamp(defaultVisible, 10, Math.Max(10, totalCandleCount));
        CandleWidth = chartWidth > 0 ? chartWidth / Math.Max(1, visible) : 8.0;
        RecalculateViewport(totalCandleCount, visible);
        Changed?.Invoke();
    }

    /// <summary>Zooms in by the given factor.</summary>
    public void ZoomIn(double factor = 1.15)
    {
        ZoomLevel = Math.Min(ZoomLevel * factor, 20.0);
        var newVisible = (int)(_totalCandleCount / ZoomLevel);
        newVisible = Math.Clamp(newVisible, 5, Math.Max(5, _totalCandleCount));
        RecalculateViewport(_totalCandleCount, newVisible);
        Changed?.Invoke();
    }

    /// <summary>Zooms out by the given factor.</summary>
    public void ZoomOut(double factor = 1.15)
    {
        ZoomLevel = Math.Max(ZoomLevel / factor, 0.1);
        var newVisible = (int)(_totalCandleCount / ZoomLevel);
        newVisible = Math.Clamp(newVisible, 5, Math.Max(5, _totalCandleCount));
        RecalculateViewport(_totalCandleCount, newVisible);
        Changed?.Invoke();
    }

    /// <summary>Pans by the given number of candles (positive = left, negative = right).</summary>
    public void Pan(int candlesDelta)
    {
        PanOffset = Math.Max(0, PanOffset + candlesDelta);
        PanOffset = Math.Min(PanOffset, Math.Max(0, _totalCandleCount - VisibleCandleCount));
        RecalculateViewport(_totalCandleCount, VisibleCandleCount);
        Changed?.Invoke();
    }

    /// <summary>Scrolls to show the most recent candles.</summary>
    public void PanToLatest()
    {
        PanOffset = 0;
        RecalculateViewport(_totalCandleCount, VisibleCandleCount);
        Changed?.Invoke();
    }

    /// <summary>Updates the Y price range from the visible candles.</summary>
    public void UpdatePriceRange(IReadOnlyList<Candle> visibleCandles)
    {
        if (visibleCandles.Count == 0) return;
        double lo = double.MaxValue, hi = double.MinValue;
        for (int i = 0; i < visibleCandles.Count; i++)
        {
            var c = visibleCandles[i];
            if ((double)c.Low  < lo) lo = (double)c.Low;
            if ((double)c.High > hi) hi = (double)c.High;
        }
        double pad = (hi - lo) * 0.05;
        PriceMin = lo - pad;
        PriceMax = hi + pad;
        if (PriceMax <= PriceMin) { PriceMax = PriceMin + 1; }
    }

    /// <summary>Converts a candle index and price to screen coordinates.</summary>
    public (double x, double y) CandleToScreen(int localIndex, double price, double plotWidth, double plotHeight)
    {
        double x = localIndex * CandleWidth + CandleWidth / 2.0;
        double range = PriceMax - PriceMin;
        double y = range > 0
            ? plotHeight - (price - PriceMin) / range * plotHeight
            : plotHeight / 2.0;
        return (x, y);
    }

    /// <summary>Converts a screen position to a candle index offset and price.</summary>
    public (int localIndex, double price) ScreenToCandle(double x, double y, double plotWidth, double plotHeight)
    {
        int idx   = (int)(x / Math.Max(1, CandleWidth));
        double range = PriceMax - PriceMin;
        double price = range > 0
            ? PriceMax - (y / plotHeight) * range
            : (PriceMax + PriceMin) / 2.0;
        return (idx, price);
    }

    private void RecalculateViewport(int total, int visible)
    {
        if (total <= 0)
        {
            ViewportStartIndex = 0;
            ViewportEndIndex   = 0;
            return;
        }
        ViewportEndIndex   = Math.Max(0, total - PanOffset);
        ViewportStartIndex = Math.Max(0, ViewportEndIndex - visible);
    }
}
