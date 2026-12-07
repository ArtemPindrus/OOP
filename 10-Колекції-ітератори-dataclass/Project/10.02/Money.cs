namespace Project;

public sealed record Money {
    public decimal Amount {
        get;
        init {
            if (value < 0)
                throw new ArgumentException($"Amount must be >= 0, got {value}");

            field = value;
        }
    }

    public string Currency {
        get;
        init {
            if (string.IsNullOrWhiteSpace(value) || value.Length != 3)
                throw new ArgumentException($"Currency must be a 3-letter code, got '{value}'");

            field = value.ToUpperInvariant();
        }
    }

    public Money(decimal amount, string currency) {
        Amount = amount;
        Currency = currency;
    }

    public Money Add(Money other) {
        if (other.Currency != Currency)
            throw new InvalidOperationException(
                $"Cannot add {other.Currency} to {Currency}");

        return new Money(Amount + other.Amount, Currency);
    }

    public bool Equals(Money? other) => other is not null 
        && Amount == other.Amount 
        && Currency == other.Currency;

    public override int GetHashCode() => HashCode.Combine(Amount, Currency);
}