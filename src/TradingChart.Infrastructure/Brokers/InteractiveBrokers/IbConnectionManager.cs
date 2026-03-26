using Microsoft.Extensions.Logging;

namespace TradingChart.Infrastructure.Brokers.InteractiveBrokers;

/// <summary>
/// Manages the raw socket lifecycle for an Interactive Brokers TWS/Gateway connection.
/// Replace the placeholder body with IBApi EClient/EWrapper calls once the IBApi DLL is referenced.
/// </summary>
public sealed class IbConnectionManager : IDisposable
{
    private readonly IbConfiguration _config;
    private readonly ILogger<IbConnectionManager> _logger;
    private bool _connected;
    private bool _disposed;

    /// <summary>True when the underlying socket is connected.</summary>
    public bool IsConnected => _connected;

    /// <summary>Initialises a new <see cref="IbConnectionManager"/>.</summary>
    public IbConnectionManager(
        IbConfiguration config,
        ILogger<IbConnectionManager> logger)
    {
        ArgumentNullException.ThrowIfNull(config);
        ArgumentNullException.ThrowIfNull(logger);
        _config = config;
        _logger = logger;
    }

    /// <summary>Opens the socket connection to TWS/Gateway.</summary>
    public async Task ConnectAsync(CancellationToken ct)
    {
        _logger.LogInformation(
            "[IB] Connecting to {Host}:{Port} (ClientId={ClientId})",
            _config.Host, _config.Port, _config.ClientId);

        // TODO: Replace with actual IBApi calls:
        //   var signal = new EReaderMonitorSignal();
        //   _client = new EClientSocket(_wrapper, signal);
        //   _client.eConnect(_config.Host, _config.Port, _config.ClientId);
        //   await WaitForConnectionAsync(ct);

        await Task.Delay(100, ct).ConfigureAwait(false); // placeholder handshake
        _connected = true;
        _logger.LogInformation("[IB] Connected");
    }

    /// <summary>Closes the socket connection.</summary>
    public async Task DisconnectAsync()
    {
        if (!_connected) return;
        _logger.LogInformation("[IB] Disconnecting...");

        // TODO: Replace with _client.eDisconnect();
        await Task.Delay(50).ConfigureAwait(false);

        _connected = false;
        _logger.LogInformation("[IB] Disconnected");
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        // Dispose EClientSocket / EReaderSignal when real IBApi is integrated.
    }
}
