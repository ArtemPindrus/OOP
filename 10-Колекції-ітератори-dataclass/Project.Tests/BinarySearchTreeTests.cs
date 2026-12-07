namespace Project.Tests;

public class BinarySearchTreeTests {
    [Fact]
    public void Height_is_correct() {
        var sut = new BinarySearchTree<int>();

        Assert.Equal(0, sut.Height());

        sut.Insert(5);
        Assert.Equal(1, sut.Height());

        sut.Insert(3);
        Assert.Equal(2, sut.Height());

        sut.Insert(7);
        Assert.Equal(2, sut.Height());

        sut.Insert(2);
        Assert.Equal(3, sut.Height());
    }

    [Fact]
    public void Count_is_correct_after_insertions() {
        var sut = new BinarySearchTree<int>();

        sut.Insert(5);
        sut.Insert(3);
        sut.Insert(7);
        sut.Insert(2);

        Assert.Equal(4, sut.Count);
    }

    [Fact]
    public void Contains_returns_true_for_existing_elements() {
        var sut = new BinarySearchTree<int>();

        sut.Insert(5);
        sut.Insert(3);
        sut.Insert(7);

        Assert.True(sut.Contains(5));
        Assert.True(sut.Contains(3));
        Assert.True(sut.Contains(7));
    }

    [Fact]
    public void Contains_returns_false_for_non_existing_elements() {
        var sut = new BinarySearchTree<int>();

        sut.Insert(5);
        sut.Insert(3);
        sut.Insert(7);

        Assert.False(sut.Contains(4));
        Assert.False(sut.Contains(6));
        Assert.False(sut.Contains(8));
    }
}