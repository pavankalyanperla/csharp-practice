using System;
using System.Collections.Generic;

class Program
{
    public static List<Book> bookDetails = new List<Book>();
    public static void Main()
    {
        Console.WriteLine("Enter number of books to add:");
        if (!int.TryParse(Console.ReadLine(), out int n)) return;

        for (int i = 1; i <= n; i++)
        {
            Console.WriteLine($"Enter details for Book {i} (Title Author):");
            string input = Console.ReadLine();
            string[] parts = input.Split(' ');
            
            if (parts.Length < 2) continue;

            bookDetails.Add(new Book
            {
                BookId = "B" + i,
                Title = parts[0],
                Author = parts[1],
                IsBorrowed = false,
                BorrowCount = 0
            });
        }

        LibraryUtility utility = new LibraryUtility(bookDetails);

        try
        {
            Console.WriteLine("\nEnter Title of book to borrow:");
            string borrowTitle = Console.ReadLine();
            var bookToBorrow = bookDetails.FirstOrDefault(b => b.Title.Equals(borrowTitle, StringComparison.OrdinalIgnoreCase));

            if (bookToBorrow != null)
            {
                bookToBorrow.BorrowBook();
                Console.WriteLine($"Successfully borrowed {bookToBorrow.Title}");
                
                Console.WriteLine($"Attempting to borrow {bookToBorrow.Title} again...");
                bookToBorrow.BorrowBook(); 
            }
        }
        catch (BookAlreadyBorrowedException ex)
        {
            Console.WriteLine(ex.Message);
        }

        Console.WriteLine("\n--- Available Books ---");
        var available = utility.GetAvailableBooks();
        foreach (var b in available) Console.WriteLine(b.Title);

        Console.WriteLine("\nEnter Author name to search:");
        string searchAuthor = Console.ReadLine();
        var authorBooks = utility.GetBooksByAuthor(searchAuthor);
        Console.WriteLine($"--- Books by {searchAuthor} ---");
        foreach (var b in authorBooks) Console.WriteLine(b.Title);
    }
    
    

    


}

class Book : IBorrowable
{
    public    string	Title{get; set;}
    public    string	Author{get; set;}
    public    string	BookId{get; set;}
    public    bool	IsBorrowed{get; set;}
    public    int	BorrowCount{get; set;}

    public void BorrowBook()
    {
        if (IsBorrowed)
            throw new BookAlreadyBorrowedException($"The book '{Title}' is already borrowed.");
        
        IsBorrowed = true;
        BorrowCount++;
    }

    public void ReturnBook()
    {
        IsBorrowed = false;
    }

}

interface IBorrowable 
{
    void BorrowBook();
    void ReturnBook();
}
public class BookAlreadyBorrowedException : Exception
{
    public BookAlreadyBorrowedException(string message): base(message){}
}
class LibraryUtility
{
    private List<Book> _books;

    public LibraryUtility(List<Book> books)
    {
        _books = books;
    }

    public List<Book> GetAvailableBooks()
    {
        return _books.Where(b => !b.IsBorrowed).ToList();
    }

    public List<Book> GetBooksByAuthor(string author)
    {
        
        return _books.Where(b => b.Author.Equals(author, StringComparison.OrdinalIgnoreCase)).ToList();  
    }
    public List<Book> GetFrequentlyBorrowedBooks(int minCount)
    {
        return _books.Where(b => b.BorrowCount >= minCount).ToList();
    }
}


