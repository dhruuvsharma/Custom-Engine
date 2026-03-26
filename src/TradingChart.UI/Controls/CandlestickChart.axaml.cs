using System.Collections.ObjectModel;
using System.Collections.Specialized;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using TradingChart.Domain.Models;
using TradingChart.UI.Controls.Chart;

namespace TradingChart.UI.Controls;

/// <summary>
/// High-performance candlestick chart control using decomposed renderers.
/// Rendering is virtualised — only candles in the visible viewport are drawn.
/// </summary>
public sealed partial class CandlestickChart : UserControl
{
    // ─── Styled Properties ───────────────────────────────────────────────────

    /// <summary>Source collection of candles to render.</summary>
    public static readonly StyledProperty<ObservableCollection<Candle>?> CandlesSourceProperty =
        AvaloniaProperty.Register<CandlestickChart, ObservableCollection<Candle>?>(nameof(CandlesSource));

    /// <summary>Current partially-formed (live) candle.</summary>
    public static readonly StyledProperty<Candle?> LiveCandleProperty =
        AvaloniaProperty.Register<CandlestickChart, Candle?>(nameof(LiveCandle));

    /// <summary>Volume profile overlay data.</summary>
    public static readonly StyledProperty<VolumeProfile?> VolumeProfileProperty =
        AvaloniaProperty.Register<CandlestickChart, VolumeProfile?>(nameof(VolumeProfile));

    /// <summary>Number of candles visible in the viewport.</summary>
    public static readonly StyledProperty<int> VisibleCandleCountProperty =
        AvaloniaProperty.Register<CandlestickChart, int>(nameof(VisibleCandleCount), 100);

    /// <summary>Pan offset from the right edge (0 = latest candle visible).</summary>
    public static readonly StyledProperty<int> PanOffsetProperty =
        AvaloniaProperty.Register<CandlestickChart, int>(nameof(PanOffset), 0);

    // ─── CLR Wrappers ────────────────────────────────────────────────────────

    /// <summary>Gets or sets the candles source collection.</summary>
    public ObservableCollection<Candle>? CandlesSource
    {
        get => GetValue(CandlesSourceProperty);
        set => SetValue(CandlesSourceProperty, value);
    }

    /// <summary>Gets or sets the live (partial) candle.</summary>
    public Candle? LiveCandle
    {
        get => GetValue(LiveCandleProperty);
        set => SetValue(LiveCandleProperty, value);
    }

    /// <summary>Gets or sets the volume profile for overlay rendering.</summary>
    public VolumeProfile? VolumeProfile
    {
        get => GetValue(VolumeProfileProperty);
        set => SetValue(VolumeProfileProperty, value);
    }

    /// <summary>Gets or sets the number of candles visible in the viewport.</summary>
    public int VisibleCandleCount
    {
        get => GetValue(VisibleCandleCountProperty);
        set => SetValue(VisibleCandleCountProperty, value);
    }

    /// <summary>Gets or sets the horizontal pan offset.</summary>
    public int PanOffset
    {
        get => GetValue(PanOffsetProperty);
        set => SetValue(PanOffsetProperty, value);
    }

    // ─── Constants ───────────────────────────────────────────────────────────
    private const double YAxisWidth  = 60.0;
    private const double XAxisHeight = 24.0;

    // ─── Renderers ───────────────────────────────────────────────────────────
    private readonly ChartScaleManager     _scale      = new();
    private readonly GridLinesRenderer     _gridLines  = new();
    private readonly CandlestickRenderer   _candles    = new();
    private readonly PriceAxisRenderer     _priceAxis  = new();
    private readonly TimeAxisRenderer      _timeAxis   = new();
    private readonly CrosshairRenderer     _crosshair  = new();

    // ─── State ───────────────────────────────────────────────────────────────
    private Point _lastPanPoint;
    private bool  _isPanning;
    private Point _mouse;
    private bool  _showCrosshair;

    // ─── Constructor ─────────────────────────────────────────────────────────

    /// <summary>Initialises a new <see cref="CandlestickChart"/>.</summary>
    public CandlestickChart()
    {
        InitializeComponent();
        ClipToBounds = true;
        Background   = new SolidColorBrush(Color.Parse("#131722"));

        CandlesSourceProperty.Changed.AddClassHandler<CandlestickChart>(OnCandlesSourceChanged);
        LiveCandleProperty.Changed.AddClassHandler<CandlestickChart>((c, _) => c.InvalidateVisual());
        VolumeProfileProperty.Changed.AddClassHandler<CandlestickChart>((c, _) => c.InvalidateVisual());
        VisibleCandleCountProperty.Changed.AddClassHandler<CandlestickChart>((c, _) => c.InvalidateVisual());
        PanOffsetProperty.Changed.AddClassHandler<CandlestickChart>((c, _) => c.InvalidateVisual());

        PointerPressed      += OnPointerPressed;
        PointerReleased     += (_, _) => _isPanning = false;
        PointerMoved        += OnPointerMoved;
        PointerWheelChanged += OnWheel;
        PointerExited       += (_, _) => { _showCrosshair = false; InvalidateVisual(); };
        DoubleTapped        += (_, _) => { _scale.PanToLatest(); InvalidateVisual(); };
    }

    // ─── Event Handlers ──────────────────────────────────────────────────────

    private static void OnCandlesSourceChanged(CandlestickChart chart, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.OldValue is ObservableCollection<Candle> old) old.CollectionChanged -= chart.OnCandlesChanged;
        if (e.NewValue is ObservableCollection<Candle> neu) neu.CollectionChanged += chart.OnCandlesChanged;
        chart.InvalidateVisual();
    }

    private void OnCandlesChanged(object? sender, NotifyCollectionChangedEventArgs e) => InvalidateVisual();

    private void OnPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        _isPanning    = true;
        _lastPanPoint = e.GetPosition(this);
        e.Handled     = true;
    }

    private void OnPointerMoved(object? sender, PointerEventArgs e)
    {
        var pos    = e.GetPosition(this);
        _mouse         = pos;
        _showCrosshair = true;

        if (_isPanning)
        {
            var dx        = pos.X - _lastPanPoint.X;
            _lastPanPoint = pos;
            var plotW     = Bounds.Width - YAxisWidth;
            if (plotW <= 0) return;
            var slotW   = plotW / Math.Max(1, VisibleCandleCount);
            var delta   = (int)(dx / slotW);
            if (delta != 0)
            {
                PanOffset = Math.Max(0, PanOffset - delta);
                _scale.PanOffset = PanOffset;
            }
        }

        InvalidateVisual();
    }

    private void OnWheel(object? sender, PointerWheelEventArgs e)
    {
        if (e.KeyModifiers.HasFlag(KeyModifiers.Control))
        {
            if (e.Delta.Y > 0) _scale.ZoomIn();
            else               _scale.ZoomOut();
            VisibleCandleCount = Math.Max(5, _scale.VisibleCandleCount);
        }
        else
        {
            PanOffset = Math.Max(0, PanOffset + (int)(-e.Delta.Y * 3));
            _scale.PanOffset = PanOffset;
        }
        e.Handled = true;
        InvalidateVisual();
    }

    // ─── Rendering ───────────────────────────────────────────────────────────

    /// <inheritdoc/>
    public override void Render(DrawingContext ctx)
    {
        base.Render(ctx);

        double w = Bounds.Width;
        double h = Bounds.Height;
        if (w < 10 || h < 10) return;

        double plotW = w - YAxisWidth;
        double plotH = h - XAxisHeight;

        // Collect all candles
        var all = new List<Candle>();
        if (CandlesSource is not null) all.AddRange(CandlesSource);
        if (LiveCandle    is not null) all.Add(LiveCandle);

        if (all.Count == 0)
        {
            ctx.DrawText(
                new FormattedText("No data", System.Globalization.CultureInfo.CurrentCulture,
                    FlowDirection.LeftToRight, Typeface.Default, 14,
                    new SolidColorBrush(Color.Parse("#787B86"))),
                new Point(plotW / 2 - 28, plotH / 2));
            return;
        }

        int visible  = Math.Max(1, VisibleCandleCount);
        int startIdx = Math.Max(0, all.Count - visible - PanOffset);
        int endIdx   = Math.Max(0, all.Count - PanOffset);
        var vis      = all.Skip(startIdx).Take(endIdx - startIdx).ToList();
        if (vis.Count == 0) return;

        // Update scale
        _scale.CandleWidth = plotW / Math.Max(1, visible);
        _scale.PanOffset   = PanOffset;
        _scale.UpdatePriceRange(vis);

        double? lastPrice = all.Count > 0 ? (double)all[^1].Close : null;

        // Render layers
        _gridLines.Render(ctx, _scale, plotW, plotH);
        _candles.Render(ctx, vis, null, _scale, plotW, plotH);
        _priceAxis.Render(ctx, _scale, plotW, plotH, lastPrice);
        _timeAxis.Render(ctx, vis, _scale, plotH);

        if (_showCrosshair)
            _crosshair.Render(ctx, _mouse.X, _mouse.Y, _scale, plotW, plotH);
    }
}
