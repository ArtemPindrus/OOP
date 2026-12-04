namespace Project.Tests;

public class ResultTests {
    [Fact]
    public void Can_unwrap_OK_result() {
        const int expected = 10;
        Result<int> sut = Result<int>.Ok(expected);

        int actual = sut.Unwrap();

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Cant_unwrap_err_result() {
        ArgumentException error = new();
        Result<int> sut = Result<int>.Err(error);

        ArgumentException unwrapError = Assert.Throws<ArgumentException>(() => sut.Unwrap());

        Assert.Equal(error, unwrapError);
    }

    [Fact]
    public void SafeDivision_not_OK_when_dividing_by_zero() {
        Result<double> sut = SafeFuncs.SafeDiv(10, 0);

        Assert.False(sut.IsOk());
    }
}
