namespace TradingChart.Domain.ValueObjects;

/// <summary>Immutable value object representing a trading instrument symbol.</summary>
public sealed record Symbol
{
    /// <summary>The underlying string value of the symbol.</summary>
    public string Value { get; }

    /// <summary>Initialises a new <see cref="Symbol"/> with the given value.</summary>
    /// <param name="value">The symbol string (e.g. "NQ", "AAPL").</param>
    /// <exception cref="ArgumentException">Thrown if value is null or whitespace.</exception>
    public Symbol(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Symbol value must not be null or whitespace.", nameof(value));
        Value = value.ToUpperInvariant().Trim();
    }

    /// <summary>Implicit conversion from <see cref="string"/> to <see cref="Symbol"/>.</summary>
    public static implicit operator Symbol(string value) => new(value);

    /// <summary>Implicit conversion from <see cref="Symbol"/> to <see cref="string"/>.</summary>
    public static implicit operator string(Symbol symbol) => symbol.Value;

    /// <inheritdoc/>
    public override string ToString() => Value;
}
