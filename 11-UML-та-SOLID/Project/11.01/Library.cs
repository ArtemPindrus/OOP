namespace Project;

public class Library {
    private readonly List<Book> _availableBooks = [];
    private readonly List<Loan> _loans = [];
    private readonly List<Member> _members = [];

    public void AddBook(Book book) => _availableBooks.Add(book);

    public void Register(Member member) {
        if (_members.Contains(member)) throw new MemberAlreadyRegisteredException(member);

        _members.Add(member);
    }

    public Loan Lend(Member member, string title) {
        if (!_members.Contains(member)) throw new MemberNotRegisteredException(member);

        if (_loans.Any(l => l.Book.Title == title && l.Member == member)) 
            throw new BookAlreadyLentException(title, member);

        Book? bookToLend = _availableBooks.FirstOrDefault(b => b.Title == title);
        if (bookToLend is null) throw new BookIsntAvailableException(title);

        Loan loan = new(member, bookToLend);
        _loans.Add(loan);

        return loan;
    }

    public void ReturnBook(Loan loan) {
        if (!_loans.Contains(loan)) throw new BookNotLentException();

        _availableBooks.Add(loan.Book);
        _loans.Remove(loan);
    }
}