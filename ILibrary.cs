
interface ILibrary
{
    void AddBook(Book book);
    void DisplayBooks();
    void UpdateBook(int id, string title, string author);
    void DeleteBook(int id);
    Book SearchByTitle(string title);
    List<Book> SearchByAuthor(string author);
}
