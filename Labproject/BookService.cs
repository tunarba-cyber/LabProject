using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labproject
{
    internal class BookService
    {
        public static void AddBook(string filePath)
        {
            Console.Clear();
            List<Book> books = Helper.Deserialize<Book>(filePath);

            Console.WriteLine("Enter Book Name:");
            string name = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Invalid Book Name.");
                Console.ReadKey();
                return;
            }
            foreach (char c in name)
            {
                if (!char.IsLetterOrDigit(c) && !char.IsWhiteSpace(c))
                {
                    Console.WriteLine("Book Name can only contain letters, digits, and spaces.");
                    Console.ReadKey();
                    return;
                }
            }

            Console.WriteLine("Enter Book Author:");
            string author = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(author))
            {
                Console.WriteLine("Invalid Book Author.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("Enter Book Stock:");
            if (!int.TryParse(Console.ReadLine(), out int stock) || stock < 0 || stock > 10000)
            {
                Console.WriteLine("Invalid Book Stock. Please enter a number between 0 and 10000.");
                Console.ReadKey();
                return;
            }

            bool duplicateExists = books.Any(b =>
                b.Name.Equals(name, StringComparison.OrdinalIgnoreCase) &&
                b.Author.Equals(author, StringComparison.OrdinalIgnoreCase));

            if (duplicateExists)
            {
                Console.WriteLine("A book with the same name and author already exists.");
                Console.ReadKey();
                return;
            }

            Book book = new Book(name, author, stock);
            books.Add(book);
            Helper.Serialize(books, filePath);

            Console.WriteLine($"Book '{name}' by '{author}' has been successfully added.");
        }
        public static void RemoveBook(string filePath)
        {
            
            List<Book> books = Helper.Deserialize<Book>(filePath);

            if (books == null || books.Count == 0)
            {
                Console.WriteLine("No books available to remove.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("Enter Book ID (GUID) to remove:");
            string input = Console.ReadLine();

            if (!Guid.TryParse(input, out Guid bookId))
            {
                Console.WriteLine("Invalid GUID format.");
                Console.ReadKey();
                return;
            }

            Book bookToRemove = books.FirstOrDefault(b => b.Id == bookId);

            if (bookToRemove == null)
            {
                Console.WriteLine("No book found with the entered ID.");
                Console.ReadKey();
                return;
            }

            books.Remove(bookToRemove);
            Helper.Serialize(books, filePath);

            Console.WriteLine($"Book '{bookToRemove.Name}' has been successfully removed.");
            Console.ReadKey();
        }
        public static void GetBookById(string filePath)
        {
            
            List<Book> books = Helper.Deserialize<Book>(filePath);

            if (books == null || books.Count == 0)
            {
                Console.WriteLine("No books available.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("Enter Book ID (GUID):");
            string input = Console.ReadLine();

            if (!Guid.TryParse(input, out Guid bookId))
            {
                Console.WriteLine("Invalid GUID format.");
                Console.ReadKey();
                return;
            }

            Book book = books.FirstOrDefault(b => b.Id == bookId);

            if (book == null)
            {
                Console.WriteLine("No book found with the entered ID.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("Book Found:");
            Console.WriteLine($"ID:     {book.Id}");
            Console.WriteLine($"Name:   {book.Name}");
            Console.WriteLine($"Author: {book.Author}");
            Console.WriteLine($"Stock:  {book.Stock}");
            Console.ReadKey();
        }
        public static void ShowAllBooks(string filePath)
        {
            Console.Clear();
            List<Book> books = Helper.Deserialize<Book>(filePath);
            if (books == null || books.Count == 0)
            {
                Console.WriteLine("No books available.");
                Console.ReadKey();
                return;
            }
            Console.WriteLine("All Books:");
            foreach (var book in books)
            {
                Console.WriteLine($"ID:     {book.Id}");
                Console.WriteLine($"Name:   {book.Name}");
                Console.WriteLine($"Author: {book.Author}");
                if (book.Stock > 0)
                {
                    Console.WriteLine($"Stock:  {book.Stock}");
                }
                else
                {
                    Console.WriteLine("Stock: Out of Stock");
                }
                Console.WriteLine($"Status: {book.Status}");
                Console.WriteLine(new string('-', 20));
            }
            Console.ReadKey();
        }
        public static void BorrowBook(string filePath)
        {
            
            List<Book> books = Helper.Deserialize<Book>(filePath);

            if (books == null || books.Count == 0)
            {
                Console.WriteLine("No books available.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("Enter Book ID (GUID):");
            string input = Console.ReadLine();

            if (!Guid.TryParse(input, out Guid bookId))
            {
                Console.WriteLine("Invalid GUID format.");
                Console.ReadKey();
                return;
            }

            Book book = books.FirstOrDefault(b => b.Id == bookId);

            if (book == null)
            {
                Console.WriteLine("No book found with the entered ID.");
                Console.ReadKey();
                return;
            }

            if (book.Stock <= 0)
            {
                Console.WriteLine($"'{book.Name}' is out of stock and cannot be borrowed.");
                Console.ReadKey();
                return;
            }

            book.Stock -= 1;
            book.Status = BookStatus.Borrowed;
            Helper.Serialize(books, filePath);

            Console.WriteLine($"Book '{book.Name}' by '{book.Author}' has been successfully borrowed.");
            Console.WriteLine($"Remaining Stock: {book.Stock}");
            Console.ReadKey();
        }
        public static void ReturnBook(string filePath)
        {
            
            List<Book> books = Helper.Deserialize<Book>(filePath);

            if (books == null || books.Count == 0)
            {
                Console.WriteLine("No books available.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("Enter Book ID (GUID):");
            string input = Console.ReadLine();

            if (!Guid.TryParse(input, out Guid bookId))
            {
                Console.WriteLine("Invalid GUID format.");
                Console.ReadKey();
                return;
            }

            Book book = books.FirstOrDefault(b => b.Id == bookId);

            if (book == null)
            {
                Console.WriteLine("No book found with the entered ID.");
                Console.ReadKey();
                return;
            }

            if (book.Status == BookStatus.Available)
            {
                Console.WriteLine($"'{book.Name}' was not borrowed, it cannot be returned.");
                Console.ReadKey();
                return;
            }

            book.Stock += 1;
            book.Status = BookStatus.Available;
            Helper.Serialize(books, filePath);

            Console.WriteLine($"Book '{book.Name}' by '{book.Author}' has been successfully returned.");
            Console.WriteLine($"Current Stock: {book.Stock}");
            Console.ReadKey();
        }
    }
}