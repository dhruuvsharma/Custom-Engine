using System.Globalization;
using Avalonia;
using Avalonia.Media;

namespace TradingChart.UI.Controls.Chart;

/// <summary>Renders the crosshair overlay (hairlines and price/time labels).</summary>
public sealed class CrosshairRenderer
{
    private static readonly Pen    CrossPen = new(
        new SolidColorBrush(Color.FromArgb(160, 149, 152, 161)), 1)
        { DashStyle = DashStyle.Dash };
    private static readonly IBrush LabelBg  = new SolidColorBrush(Color.Parse("#363A45"));

    /// <summary>Renders the crosshair at the given screen position.</summary>
    public void Render(
        DrawingContext ctx,
        double mouseX, double mouseY,
        ChartScaleManager scale,
        double plotWidth, double plotHeight)
    {
        if (mouseX < 0 || mouseY < 0 || mouseX > plotWidth || mouseY > plotHeight) return;

        ctx.DrawLine(CrossPen, new Point(0, mouseY), new Point(plotWidth, mouseY));
        ctx.DrawLine(CrossPen, new Point(mouseX, 0), new Point(mouseX, plotHeight));

        // Price label on right axis
        double range = scale.PriceMax - scale.PriceMin;
        if (range <= 0) return;
        double price = scale.PriceMax - (mouseY / plotHeight) * range;
        ctx.FillRectangle(LabelBg, new Rect(plotWidth, mouseY - 9, 60, 18));
        var ft = new FormattedText(
            price.ToString("F2", CultureInfo.InvariantCulture),
            CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
            Typeface.Default, 10, new SolidColorBrush(Colors.White));
        ctx.DrawText(ft, new Point(plotWidth + 3, mouseY - 7));
    }
}
