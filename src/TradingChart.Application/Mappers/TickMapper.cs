using TradingChart.Domain.Models;
using TradingChart.Application.DTOs;

namespace TradingChart.Application.Mappers;

/// <summary>Maps between <see cref="Tick"/> domain structs and <see cref="TickDto"/>.</summary>
public static class TickMapper
{
    /// <summary>Maps a domain tick to its DTO.</summary>
    public static TickDto ToDto(Tick tick) => new()
    {
        Symbol = tick.Symbol.Value,
        Price = tick.Price,
        Size = tick.Size,
        Timestamp = tick.Timestamp,
        BrokerType = tick.BrokerType,
        IsBid = tick.IsBid,
        IsAsk = tick.IsAsk
    };

    /// <summary>Maps a DTO back to a domain tick.</summary>
    public static Tick ToDomain(TickDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        return new Tick
        {
            Symbol = dto.Symbol,
            Price = dto.Price,
            Size = dto.Size,
            Timestamp = dto.Timestamp,
            BrokerType = dto.BrokerType,
            IsBid = dto.IsBid,
            IsAsk = dto.IsAsk
        };
    }
}
