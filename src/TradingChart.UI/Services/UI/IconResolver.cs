using TradingChart.Application.Interfaces.UI;

namespace TradingChart.UI.Services.UI;

/// <summary>Resolves application icon paths from the embedded Assets/Icons folder.</summary>
public sealed class IconResolver : IIconResolver
{
    private readonly string? _icoPath;
    private readonly string? _pngPath;

    /// <summary>Initialises a new <see cref="IconResolver"/> scanning Assets/Icons at startup.</summary>
    public IconResolver()
    {
        var assetsDir = Path.Combine(AppContext.BaseDirectory, "Assets", "Icons");
        if (!Directory.Exists(assetsDir)) return;

        _icoPath = Directory.GetFiles(assetsDir, "*.ico").FirstOrDefault();
        _pngPath = Directory.GetFiles(assetsDir, "*.png").FirstOrDefault();
    }

    /// <inheritdoc/>
    public string? ResolveApplicationIcon() => _icoPath;

    /// <inheritdoc/>
    public string? ResolveApplicationLogo() => _pngPath;
}
