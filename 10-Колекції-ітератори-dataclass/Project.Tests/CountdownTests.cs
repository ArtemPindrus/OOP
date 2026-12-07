namespace Project.Tests;

public class CountdownTests {
    [Fact]
    public void Countdown_sequence_is_correct() {
        var countdown = new Countdown(5);
        var expected = new int[] { 5, 4, 3, 2, 1 };

        Assert.Equal(expected, countdown);
    }
}