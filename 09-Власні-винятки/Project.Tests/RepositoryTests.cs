namespace Project.Tests;

public class RepositoryTests {
    [Fact]
    public void Finds_correct_item() {
        MyUser user1 = new(1, "Bob");
        MyUser user2 = new(2, "Martin");
        Repository<MyUser> sut = new(new Dictionary<int, MyUser>() {
            { 1, user1 },
            { 2, user2 },
        });

        MyUser actual = sut.Get(1);

        Assert.Equal(user1, actual);
    }

    [Fact]
    public void Throws_when_cant_find_item() {
        Repository<MyUser> sut = new(new Dictionary<int, MyUser>() {
            { 1, new(1, "Bob") },
            { 2, new(2, "Martin") },
        });

        Assert.Throws<NotFoundException>(() => sut.Get(3));
    }
}