using System.Collections.ObjectModel;
using System.Windows.Input;
using Dock.Model.ReactiveUI.Controls;
using ReactiveUI;

namespace TradingChart.UI.ViewModels.Dock;

/// <summary>ViewModel for the Signal Log tool panel.</summary>
public sealed class SignalLogViewModel : Tool
{
    private bool _isPaused;

    /// <summary>When true, new signals are not added to <see cref="Entries"/>.</summary>
    public bool IsPaused
    {
        get => _isPaused;
        set => this.RaiseAndSetIfChanged(ref _isPaused, value);
    }

    /// <summary>Log entries (max 500).</summary>
    public ObservableCollection<SignalLogEntryViewModel> Entries { get; } = new();

    /// <summary>Clears all log entries.</summary>
    public ICommand ClearCommand { get; }

    /// <summary>Toggles pause state.</summary>
    public ICommand TogglePauseCommand { get; }

    /// <summary>Initialises a new <see cref="SignalLogViewModel"/>.</summary>
    public SignalLogViewModel()
    {
        ClearCommand       = ReactiveCommand.Create(() => Entries.Clear());
        TogglePauseCommand = ReactiveCommand.Create(() => IsPaused = !IsPaused);
    }
}

/// <summary>Single entry in the signal log.</summary>
public sealed class SignalLogEntryViewModel
{
    /// <summary>Time of the signal.</summary>
    public string Time       { get; init; } = string.Empty;

    /// <summary>Instrument symbol.</summary>
    public string Symbol     { get; init; } = string.Empty;

    /// <summary>Chart timeframe string.</summary>
    public string Timeframe  { get; init; } = string.Empty;

    /// <summary>Signal direction label (LONG/SHORT/NEUTRAL).</summary>
    public string Direction  { get; init; } = string.Empty;

    /// <summary>Strategy name.</summary>
    public string Strategy   { get; init; } = string.Empty;

    /// <summary>Signal strength 0-100.</summary>
    public double Strength   { get; init; }

    /// <summary>Detail text.</summary>
    public string Details    { get; init; } = string.Empty;
}
