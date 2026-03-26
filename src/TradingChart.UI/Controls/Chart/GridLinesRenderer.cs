using Avalonia;
using Avalonia.Media;

namespace TradingChart.UI.Controls.Chart;

/// <summary>Renders background grid lines onto the chart canvas.</summary>
public sealed class GridLinesRenderer
{
    private static readonly IBrush GridBrush = new SolidColorBrush(Color.Parse("#1E2230"));
    private static readonly Pen    GridPen   = new(GridBrush, 1);

    /// <summary>Renders horizontal price grid lines.</summary>
    public void Render(DrawingContext ctx, ChartScaleManager scale, double plotWidth, double plotHeight)
    {
        const int lines = 5;
        double range = scale.PriceMax - scale.PriceMin;
        if (range <= 0) return;

        for (int g = 0; g <= lines; g++)
        {
            double y = plotHeight * g / lines;
            ctx.DrawLine(GridPen, new Point(0, y), new Point(plotWidth, y));
        }
    }
}
