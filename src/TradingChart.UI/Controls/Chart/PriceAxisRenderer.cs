using System.Globalization;
using Avalonia;
using Avalonia.Media;

namespace TradingChart.UI.Controls.Chart;

/// <summary>Renders the right-side price axis with labels and the current price line.</summary>
public sealed class PriceAxisRenderer
{
    private const double AxisWidth = 60.0;
    private static readonly IBrush TextBrush  = new SolidColorBrush(Color.Parse("#787B86"));
    private static readonly IBrush LabelBg    = new SolidColorBrush(Color.Parse("#363A45"));
    private static readonly Pen    PricePen   = new(new SolidColorBrush(Color.Parse("#2962FF")), 1)
        { DashStyle = DashStyle.Dash };

    /// <summary>Renders price labels and a current-price dashed line.</summary>
    public void Render(
        DrawingContext ctx,
        ChartScaleManager scale,
        double plotWidth,
        double plotHeight,
        double? currentPrice)
    {
        const int lines = 5;
        double range = scale.PriceMax - scale.PriceMin;
        if (range <= 0) return;

        var tf = Typeface.Default;
        for (int g = 0; g <= lines; g++)
        {
            double y     = plotHeight * g / lines;
            double price = scale.PriceMax - range * g / lines;
            var ft = new FormattedText(
                price.ToString("F2", CultureInfo.InvariantCulture),
                CultureInfo.CurrentCulture, FlowDirection.LeftToRight, tf, 10, TextBrush);
            ctx.DrawText(ft, new Point(plotWidth + 3, y - 7));
        }

        if (currentPrice.HasValue)
        {
            double cy = plotHeight - (currentPrice.Value - scale.PriceMin) / range * plotHeight;
            if (cy >= 0 && cy <= plotHeight)
            {
                ctx.DrawLine(PricePen, new Point(0, cy), new Point(plotWidth, cy));
                ctx.FillRectangle(LabelBg, new Rect(plotWidth, cy - 9, AxisWidth, 18));
                var ft = new FormattedText(
                    currentPrice.Value.ToString("F2", CultureInfo.InvariantCulture),
                    CultureInfo.CurrentCulture, FlowDirection.LeftToRight, tf, 10,
                    new SolidColorBrush(Colors.White));
                ctx.DrawText(ft, new Point(plotWidth + 3, cy - 7));
            }
        }
    }
}
