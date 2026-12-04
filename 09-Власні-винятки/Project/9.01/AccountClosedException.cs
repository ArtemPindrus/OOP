namespace Project;

public class AccountClosedException : BankError {
    public AccountClosedException() : base("Account is closed") { }
}
