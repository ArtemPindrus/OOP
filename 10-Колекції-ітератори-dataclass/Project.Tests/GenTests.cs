namespace Project.Tests;

public class GenTests {
    [Fact]
    public void Chunk_returns_chunks_of_specified_size() {
        var seq = new[] { 1, 2, 3, 4, 5, 6, 7 };

        var chunks = Gen.Chunks(seq, 3).ToList();

        Assert.Equal(3, chunks.Count);
        Assert.Equal([1, 2, 3], chunks[0]);
        Assert.Equal([4, 5, 6], chunks[1]);
        Assert.Equal([7], chunks[2]);
    }

    [Fact]
    public void Windows_returns_sliding_windows_of_specified_size() {
        var seq = new[] { 1, 2, 3, 4, 5 };

        var windows = Gen.Windows(seq, 3).ToList();

        Assert.Equal(3, windows.Count);
        Assert.Equal([1, 2, 3], windows[0]);
        Assert.Equal([2, 3, 4], windows[1]);
        Assert.Equal([3, 4, 5], windows[2]);
    }

    [Fact]
    public void Take_returns_first_n_items() {
        var seq = new[] { 1, 2, 3, 4, 5 };

        var taken = Gen.Take(seq, 3).ToList();

        Assert.Equal([1, 2, 3], taken);
    }
}