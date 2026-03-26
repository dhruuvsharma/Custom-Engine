namespace TradingChart.Domain.ValueObjects;

/// <summary>Immutable value object representing a closed time range.</summary>
public sealed record TimeRange
{
    /// <summary>Start of the range (inclusive).</summary>
    public DateTimeOffset From { get; }

    /// <summary>End of the range (inclusive).</summary>
    public DateTimeOffset To { get; }

    /// <summary>Duration of the range.</summary>
    public TimeSpan Duration => To - From;

    /// <summary>Initialises a new <see cref="TimeRange"/>.</summary>
    /// <param name="from">Start timestamp.</param>
    /// <param name="to">End timestamp; must be after <paramref name="from"/>.</param>
    /// <exception cref="ArgumentException">Thrown if <paramref name="to"/> is before <paramref name="from"/>.</exception>
    public TimeRange(DateTimeOffset from, DateTimeOffset to)
    {
        if (to < from)
            throw new ArgumentException("'To' must be equal to or after 'From'.", nameof(to));
        From = from;
        To = to;
    }

    /// <summary>Returns true if the given timestamp falls within this range.</summary>
    public bool Contains(DateTimeOffset timestamp) => timestamp >= From && timestamp <= To;

    /// <summary>Returns true if this range overlaps with <paramref name="other"/>.</summary>
    public bool Overlaps(TimeRange other) => From <= other.To && To >= other.From;

    /// <inheritdoc/>
    public override string ToString() => $"[{From:u} – {To:u}]";
}
