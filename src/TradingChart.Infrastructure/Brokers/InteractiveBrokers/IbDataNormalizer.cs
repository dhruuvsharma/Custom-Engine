using System.Globalization;
using TradingChart.Domain.Enums;
using TradingChart.Domain.Models;

namespace TradingChart.Infrastructure.Brokers.InteractiveBrokers;

/// <summary>
/// Converts IB-API-specific data types and formats into domain model objects.
/// </summary>
public sealed class IbDataNormalizer
{
    /// <summary>Normalises a raw IB historical bar into a domain <see cref="Candle"/>.</summary>
    public Candle NormalizeCandle(
        string symbol,
        string ibDate,
        double open,
        double high,
        double low,
        double close,
        decimal volume,
        Timeframe timeframe)
    {
        return new Candle
        {
            Symbol     = symbol,
            Open       = (decimal)open,
            High       = (decimal)high,
            Low        = (decimal)low,
            Close      = (decimal)close,
            Volume     = volume,
            BuyVolume  = 0,  // IB historical bars do not split buy/sell volume
            SellVolume = 0,
            Timestamp  = ParseIbDate(ibDate),
            Timeframe  = timeframe,
            BrokerType = BrokerType.InteractiveBrokers,
            IsPartial  = false
        };
    }

    /// <summary>Normalises an IB real-time tick event into a domain <see cref="Tick"/>.</summary>
    public static Tick NormalizeTick(
        string symbol,
        double price,
        decimal size,
        bool isBid,
        bool isAsk)
    {
        return new Tick
        {
            Symbol     = symbol,
            Price      = (decimal)price,
            Size       = size,
            Timestamp  = DateTimeOffset.UtcNow,
            BrokerType = BrokerType.InteractiveBrokers,
            IsBid      = isBid,
            IsAsk      = isAsk
        };
    }

    /// <summary>Converts a <see cref="Timeframe"/> to the IB bar-size string.</summary>
    public static string TimeframeToIbBarSize(Timeframe tf) => tf switch
    {
        Timeframe.Second1  => "1 secs",
        Timeframe.Second5  => "5 secs",
        Timeframe.Minute1  => "1 min",
        Timeframe.Minute5  => "5 mins",
        Timeframe.Minute15 => "15 mins",
        Timeframe.Minute30 => "30 mins",
        Timeframe.Hour1    => "1 hour",
        Timeframe.Hour4    => "4 hours",
        Timeframe.Daily    => "1 day",
        Timeframe.Weekly   => "1 week",
        _                  => "1 min"
    };

    private static DateTimeOffset ParseIbDate(string date)
    {
        var cleaned = date.Trim();

        // Daily format: "yyyyMMdd"
        if (cleaned.Length == 8 &&
            DateTimeOffset.TryParseExact(cleaned, "yyyyMMdd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal, out var d))
            return d;

        // Intraday formats: "yyyyMMdd HH:mm:ss" or "yyyyMMdd  HH:mm:ss"
        if (DateTimeOffset.TryParseExact(cleaned,
                ["yyyyMMdd HH:mm:ss", "yyyyMMdd  HH:mm:ss"],
                CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal, out var dt))
            return dt;

        return DateTimeOffset.UtcNow;
    }
}
