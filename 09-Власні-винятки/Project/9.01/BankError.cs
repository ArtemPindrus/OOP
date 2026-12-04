namespace Project;

public class BankError : Exception {
    public BankError(string message) : base(message) { }
}
