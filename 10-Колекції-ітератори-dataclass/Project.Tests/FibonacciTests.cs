namespace Project.Tests;

public class FibonacciTests {
    [Fact]
    public void Fibonacci_sequence_is_correct() {
        var fib = new Fibonacci(10);
        var expected = new long[] { 0, 1, 1, 2, 3, 5, 8, 13, 21, 34 };

        Assert.Equal(expected, fib);
    }
}
