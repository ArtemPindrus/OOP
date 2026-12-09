namespace Project.Tests; 

public class LibraryTests {
    [Fact]
    public void Not_registered_member_cannot_lend() {
        Library sut = new();
        Member member = new("John Doe");

        Assert.Throws<MemberNotRegisteredException>(() => sut.Lend(member, "Book"));
    }

    [Fact]
    public void Member_cannot_lend_the_same_book_twice() {
        Library sut = new();
        Member member = new("John Doe");
        Book book = new("Book", "Author");
        Book book2 = new("Book", "Author");
        sut.Register(member);
        sut.AddBook(book);
        sut.AddBook(book2);

        sut.Lend(member, "Book");

        Assert.Throws<BookAlreadyLentException>(() => sut.Lend(member, "Book"));
    }

    [Fact]
    public void Cant_register_member_twice() {
        Library sut = new();
        Member member = new("John Doe");
        sut.Register(member);

        Assert.Throws<MemberAlreadyRegisteredException>(() => sut.Register(member));
    }
}