using TradingChart.Domain.Models;
using TradingChart.Domain.Enums;

namespace TradingChart.Application.Interfaces.Factories;

/// <summary>Creates new chart document view model instances.</summary>
public interface IChartDocumentViewModelFactory
{
    /// <summary>Creates a chart document view model for the given instrument and timeframe.</summary>
    object Create(Instrument instrument, Timeframe timeframe);
}
