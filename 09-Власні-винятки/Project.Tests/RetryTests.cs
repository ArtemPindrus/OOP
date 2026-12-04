namespace Project.Tests;

public class RetryTests {
    Func<int> MakeUnstable(int failures) {
        int calls = 0;
        return () =>
        {
            calls++;
            if (calls <= failures)
                throw new TimeoutException($"call #{calls} timed out");
            return 42;
        };
    }

    [Fact]
    public void Run_throws_when_attempts_is_less_than_1() {
        Assert.Throws<ArgumentOutOfRangeException>(() => Retry.Run(() => 1, 0));
    }

    [Fact]
    public void Run_trivial_function_passes() {
        int v = Retry.Run(() => 1, 10);

        Assert.Equal(1, v);
    }
    
    [Fact]
    public void Run_retries_until_success() {
        int v = Retry.Run(MakeUnstable(3), 10, typeof(TimeoutException));

        Assert.Equal(42, v);
    }
}