using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using TradingChart.Domain.Enums;
using TradingChart.UI.ViewModels.Base;

namespace TradingChart.UI.ViewModels;

/// <summary>ViewModel for the timeframe selector control.</summary>
public sealed partial class TimeframeSelectorViewModel : ViewModelBase
{
    [ObservableProperty] private Timeframe _selectedTimeframe = Timeframe.Minute1;

    /// <summary>Timeframes available for selection.</summary>
    public ObservableCollection<Timeframe> AvailableTimeframes { get; } =
    [
        Timeframe.Second1, Timeframe.Second5,
        Timeframe.Minute1, Timeframe.Minute5, Timeframe.Minute15, Timeframe.Minute30,
        Timeframe.Hour1, Timeframe.Hour4,
        Timeframe.Daily, Timeframe.Weekly
    ];
}
