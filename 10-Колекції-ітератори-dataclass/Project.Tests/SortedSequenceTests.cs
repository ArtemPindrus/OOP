namespace Project.Tests;

public class SortedSequenceTests {
    [Fact]
    public void Is_sorted_after_construction() {
        var seq = new SortedSequence<int>([5, 3, 1, 4, 2]);

        Assert.Equal(new[] { 1, 2, 3, 4, 5 }, seq);
    }

    [Fact]
    public void Is_sorted_after_add() {
        var seq = new SortedSequence<int>([5, 3, 1, 4, 2]);

        seq.Add(0);
        seq.Add(6);

        Assert.Equal(new[] { 0, 1, 2, 3, 4, 5, 6 }, seq);
    }

    [Fact]
    public void Slice_returns_correct_part() {
        var seq = new SortedSequence<int>([5, 3, 1, 4, 2]);

        var part = seq.Slice(1, 3);

        Assert.Equal(new[] { 2, 3, 4 }, part);
    }
}