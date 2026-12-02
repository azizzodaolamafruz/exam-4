
class Library : ILibrary
{
    List<Book> books = new List<Book>();

    public void AddBook(Book book)
    {
        try
        {
            books.Add(book);
            Console.WriteLine("Added");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }

    public void DisplayBooks()
    {
        try
        {
            foreach (Book b in books)
                Console.WriteLine(b.Id + " " + b.Title + " " + b.Author);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }

    public void UpdateBook(int id, string title, string author)
    {
        try
        {
            foreach (Book b in books)
            {
                if (b.Id == id)
                {
                    b.Title = title;
                    b.Author = author;
                    Console.WriteLine("Updated");
                    return;
                }
            }
            Console.WriteLine("Not found");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }

    public void DeleteBook(int id)
    {
        try
        {
            foreach (Book b in books)
            {
                if (b.Id == id)
                {
                    books.Remove(b);
                    Console.WriteLine("Deleted");
                    return;
                }
            }
            Console.WriteLine("Not found");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }

    public Book SearchByTitle(string title)
    {
        try
        {
            foreach (Book b in books)
                if (b.Title == title)
                    return b;
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
        return null;
    }

    public List<Book> SearchByAuthor(string author)
    {
        List<Book> result = new List<Book>();
        try
        {
            foreach (Book b in books)
                if (b.Author == author)
                    result.Add(b);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
        return result;
    }
}
