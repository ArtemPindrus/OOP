namespace Project;

public class BookNotLentException : Exception {
    public BookNotLentException() : base("The book is not currently lent out.") {
    }
}

