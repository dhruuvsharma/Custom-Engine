using TradingChart.Domain.Models;
using TradingChart.Application.DTOs;

namespace TradingChart.Application.Mappers;

/// <summary>Maps between <see cref="Candle"/> domain objects and <see cref="CandleDto"/>.</summary>
public static class CandleMapper
{
    /// <summary>Maps a domain candle to its DTO representation.</summary>
    public static CandleDto ToDto(Candle candle)
    {
        ArgumentNullException.ThrowIfNull(candle);
        return new CandleDto
        {
            Symbol = candle.Symbol.Value,
            Open = candle.Open,
            High = candle.High,
            Low = candle.Low,
            Close = candle.Close,
            Volume = candle.Volume,
            BuyVolume = candle.BuyVolume,
            SellVolume = candle.SellVolume,
            Timestamp = candle.Timestamp,
            Timeframe = candle.Timeframe,
            BrokerType = candle.BrokerType,
            IsPartial = candle.IsPartial
        };
    }

    /// <summary>Maps a DTO back to a domain candle.</summary>
    public static Candle ToDomain(CandleDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        return new Candle
        {
            Symbol = dto.Symbol,
            Open = dto.Open,
            High = dto.High,
            Low = dto.Low,
            Close = dto.Close,
            Volume = dto.Volume,
            BuyVolume = dto.BuyVolume,
            SellVolume = dto.SellVolume,
            Timestamp = dto.Timestamp,
            Timeframe = dto.Timeframe,
            BrokerType = dto.BrokerType,
            IsPartial = dto.IsPartial
        };
    }
}
