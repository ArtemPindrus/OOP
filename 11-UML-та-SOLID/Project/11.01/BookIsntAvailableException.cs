namespace Project;

public class BookIsntAvailableException : Exception {
    public BookIsntAvailableException(string title) : base($"The book '{title}' isn't available in the library.") {
    }
}

