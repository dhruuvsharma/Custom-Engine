namespace TradingChart.Application.Interfaces.UI;

/// <summary>Resolves application icon assets from the embedded resource path.</summary>
public interface IIconResolver
{
    /// <summary>Returns the path to the primary application .ico file, or null.</summary>
    string? ResolveApplicationIcon();

    /// <summary>Returns the path to the primary application .png logo, or null.</summary>
    string? ResolveApplicationLogo();
}
