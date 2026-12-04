namespace Project.Tests;

public class AccountTests {
    [Fact]
    public void Cant_withdraw_when_closed() {
        Account sut = new(10, isClosed: true);

        Assert.Throws<AccountClosedException>(() => sut.Withdraw(1m));
    }

    [Fact]
    public void Cant_deposit_when_closed() {
        Account sut = new(10, isClosed: true);

        Assert.Throws<AccountClosedException>(() => sut.Deposit(1m));
    }

    [Fact]
    public void Cant_withdraw_more_than_balance() {
        Account sut = new(10);

        Assert.Throws<InsufficientFundsException>(() => sut.Withdraw(11m));
    }
}
