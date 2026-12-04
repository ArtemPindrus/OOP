using Project.Exceptions;

namespace Project;

public class Account {
    public decimal Balance { get; private set; }
    public bool IsClosed { get; private set; }

    public Account(decimal initialBalance = 0m, bool isClosed = false) {
        ArgumentNegativeException.ThrowIfNegative(initialBalance);

        Balance = initialBalance;
        IsClosed = isClosed;
    }

    public void Deposit(decimal amount) {
        ArgumentNegativeException.ThrowIfNegative(amount);

        EnsureOpen();
        Balance += amount;
    }

    public void Withdraw(decimal amount) {
        ArgumentNegativeException.ThrowIfNegative(amount);

        EnsureOpen();
        if (amount > Balance)
            throw new InsufficientFundsException(Balance, amount);

        Balance -= amount;
    }

    public void Close() => IsClosed = true;

    private void EnsureOpen() {
        if (IsClosed) throw new AccountClosedException();
    }
}