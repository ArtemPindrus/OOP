namespace Project.Tests;

public class UserServiceTests {
    [Fact]
    public void Finds_correct_user() {
        MyUser user1 = new(1, "Bob");
        MyUser user2 = new(2, "Martin");
        Repository<MyUser> repo = new(new Dictionary<int, MyUser>() {
            { 1, user1 },
            { 2, user2 },
        });

        UserService sut = new(repo);
        MyUser actual = sut.GetUser(1);

        Assert.Equal(user1, actual);
    }

    [Fact]
    public void Throws_when_cant_find_item() {
        MyUser user1 = new(1, "Bob");
        MyUser user2 = new(2, "Martin");
        Repository<MyUser> repo = new(new Dictionary<int, MyUser>() {
            { 1, user1 },
            { 2, user2 },
        });

        UserService sut = new(repo);

        Assert.Throws<UserNotFoundException>(() => sut.GetUser(3));
    }
}