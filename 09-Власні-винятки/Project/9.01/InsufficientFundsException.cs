namespace Project;

public class InsufficientFundsException : BankError {
    public decimal Balance { get; }
    public decimal Needed { get; }

    public InsufficientFundsException(decimal balance, decimal needed)
        : base($"Insufficient funds: balance {balance}, needed {needed}") {
        Balance = balance;
        Needed = needed;
    }
}
