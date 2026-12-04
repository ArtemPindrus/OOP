using System.Diagnostics.Contracts;

namespace Project.Tests;

public class StackTests {
    [Fact]
    public void Cant_pop_when_empty() {
        Stack<int> sut = new();

        Assert.Throws<ContractException>(() => sut.Pop());
    }

    [Fact]
    public void Can_pop_when_not_empty() {
        Stack<int> sut = new();
        sut.Push(2);

        int a = sut.Pop();

        Assert.Equal(2, a);
    }
}

public class ContractsTests {
    [Fact]
    public void Requeirs_Throws_when_precondition_fails() {
        Func<int, int> fn = (int i) => i * 2;
        Func<int, bool> pred = i => i > 0;
        Func<int, int> func = Contracts.Requires(fn, pred, "Argument should be greater then zero.");

        Assert.Throws<ContractException>(() => func.Invoke(-1));
    }
}