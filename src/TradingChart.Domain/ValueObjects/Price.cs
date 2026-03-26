namespace TradingChart.Domain.ValueObjects;

/// <summary>Immutable value object wrapping a decimal price with comparison semantics.</summary>
public readonly record struct Price : IComparable<Price>
{
    /// <summary>The raw decimal value of the price.</summary>
    public decimal Value { get; }

    /// <summary>Initialises a new <see cref="Price"/>.</summary>
    /// <param name="value">The price value; must be non-negative.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if value is negative.</exception>
    public Price(decimal value)
    {
        if (value < 0)
            throw new ArgumentOutOfRangeException(nameof(value), "Price cannot be negative.");
        Value = value;
    }

    /// <inheritdoc/>
    public int CompareTo(Price other) => Value.CompareTo(other.Value);

    /// <summary>Returns true if this price is greater than <paramref name="other"/>.</summary>
    public static bool operator >(Price left, Price right) => left.Value > right.Value;

    /// <summary>Returns true if this price is less than <paramref name="other"/>.</summary>
    public static bool operator <(Price left, Price right) => left.Value < right.Value;

    /// <summary>Returns true if this price is greater than or equal to <paramref name="other"/>.</summary>
    public static bool operator >=(Price left, Price right) => left.Value >= right.Value;

    /// <summary>Returns true if this price is less than or equal to <paramref name="other"/>.</summary>
    public static bool operator <=(Price left, Price right) => left.Value <= right.Value;

    /// <summary>Adds two prices.</summary>
    public static Price operator +(Price left, Price right) => new(left.Value + right.Value);

    /// <summary>Subtracts two prices.</summary>
    public static Price operator -(Price left, Price right) => new(left.Value - right.Value);

    /// <summary>Implicit conversion from <see cref="decimal"/>.</summary>
    public static implicit operator Price(decimal value) => new(value);

    /// <summary>Implicit conversion to <see cref="decimal"/>.</summary>
    public static implicit operator decimal(Price price) => price.Value;

    /// <inheritdoc/>
    public override string ToString() => Value.ToString("G");
}
