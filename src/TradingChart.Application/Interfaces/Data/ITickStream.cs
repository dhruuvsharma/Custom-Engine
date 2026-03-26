using TradingChart.Domain.Models;

namespace TradingChart.Application.Interfaces.Data;

/// <summary>Represents a raw tick data stream (source side).</summary>
public interface ITickStream
{
    /// <summary>Observable of incoming ticks.</summary>
    IObservable<Tick> Ticks { get; }

    /// <summary>Starts the stream.</summary>
    Task StartAsync(CancellationToken ct = default);

    /// <summary>Stops the stream.</summary>
    Task StopAsync();
}
