namespace Project;

public class BookAlreadyLentException : Exception {
    public BookAlreadyLentException(string title, Member member) : base($"The book '{title}' is already lent by '{member.Name}'.") {
    }
}

