using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using TradingChart.Domain.Models;

namespace TradingChart.UI.Controls;

/// <summary>Renders volume bars below the candlestick chart.</summary>
public sealed partial class VolumeChart : UserControl
{
    /// <summary>Source collection of candles.</summary>
    public static readonly StyledProperty<ObservableCollection<Candle>?> CandlesSourceProperty =
        AvaloniaProperty.Register<VolumeChart, ObservableCollection<Candle>?>(nameof(CandlesSource));

    /// <summary>Number of visible candles (must match CandlestickChart).</summary>
    public static readonly StyledProperty<int> VisibleCandleCountProperty =
        AvaloniaProperty.Register<VolumeChart, int>(nameof(VisibleCandleCount), 100);

    /// <summary>Pan offset (must match CandlestickChart).</summary>
    public static readonly StyledProperty<int> PanOffsetProperty =
        AvaloniaProperty.Register<VolumeChart, int>(nameof(PanOffset), 0);

    /// <summary>Gets or sets the candle source.</summary>
    public ObservableCollection<Candle>? CandlesSource
    {
        get => GetValue(CandlesSourceProperty);
        set => SetValue(CandlesSourceProperty, value);
    }

    /// <summary>Gets or sets the visible candle count.</summary>
    public int VisibleCandleCount
    {
        get => GetValue(VisibleCandleCountProperty);
        set => SetValue(VisibleCandleCountProperty, value);
    }

    /// <summary>Gets or sets the pan offset.</summary>
    public int PanOffset
    {
        get => GetValue(PanOffsetProperty);
        set => SetValue(PanOffsetProperty, value);
    }

    private const double YAxisWidth   = 60.0;
    private const double CandleMargin = 0.15;

    private static readonly IBrush BullBrush = new SolidColorBrush(Color.FromArgb(180, 38, 166, 154));
    private static readonly IBrush BearBrush = new SolidColorBrush(Color.FromArgb(180, 239, 83, 80));
    private static readonly IBrush TextBrush = new SolidColorBrush(Color.Parse("#888888"));

    /// <summary>Initialises a new <see cref="VolumeChart"/>.</summary>
    public VolumeChart()
    {
        InitializeComponent();
        CandlesSourceProperty.Changed.AddClassHandler<VolumeChart>(OnCandlesSourceChanged);
        VisibleCandleCountProperty.Changed.AddClassHandler<VolumeChart>((c, _) => c.InvalidateVisual());
        PanOffsetProperty.Changed.AddClassHandler<VolumeChart>((c, _) => c.InvalidateVisual());
    }

    private static void OnCandlesSourceChanged(VolumeChart chart, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.OldValue is ObservableCollection<Candle> old)
            old.CollectionChanged -= chart.OnCandlesChanged;
        if (e.NewValue is ObservableCollection<Candle> neu)
            neu.CollectionChanged += chart.OnCandlesChanged;
        chart.InvalidateVisual();
    }

    private void OnCandlesChanged(object? sender, NotifyCollectionChangedEventArgs e) =>
        InvalidateVisual();

    /// <inheritdoc/>
    public override void Render(DrawingContext ctx)
    {
        base.Render(ctx);

        var w = Bounds.Width - YAxisWidth;
        var h = Bounds.Height;
        if (w < 10 || h < 10 || CandlesSource is null || CandlesSource.Count == 0) return;

        var all      = CandlesSource.ToList();
        var visible  = VisibleCandleCount;
        var offset   = PanOffset;
        var startIdx = Math.Max(0, all.Count - visible - offset);
        var endIdx   = Math.Max(0, all.Count - offset);
        var visibles = all.Skip(startIdx).Take(endIdx - startIdx).ToList();
        if (visibles.Count == 0) return;

        decimal maxVol = visibles.Max(c => c.Volume);
        if (maxVol == 0) return;

        var slotW = w / Math.Max(1, visible);
        var bodyW = Math.Max(1, slotW * (1 - CandleMargin * 2));

        for (int i = 0; i < visibles.Count; i++)
        {
            var c      = visibles[i];
            double barH = (double)(c.Volume / maxVol) * h;
            double x   = i * slotW + slotW * CandleMargin;
            var brush  = c.IsBullish ? BullBrush : BearBrush;
            ctx.FillRectangle(brush, new Rect(x, h - barH, bodyW, barH));
        }

        // Max volume label
        ctx.DrawText(
            new FormattedText(maxVol.ToString("N0"), CultureInfo.CurrentCulture,
                FlowDirection.LeftToRight, Typeface.Default, 9, TextBrush),
            new Point(w + 2, 2));
    }
}
