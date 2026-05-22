using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labproject
{
    internal class AppManagement
    { 
        public static readonly string BooksFilePath = @"C:\Users\Pc\source\repos\Labproject\Labproject\Book.json";
        public static void Run()
        {
           
            while(true)
            {
                Console.Clear();
                DisplayMenu();
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        BookService.AddBook(BooksFilePath);
                        break;
                    case "2":
                        BookService.ShowAllBooks(BooksFilePath);
                        BookService.RemoveBook(BooksFilePath);
                        break;
                    case "3":
                        BookService.ShowAllBooks(BooksFilePath);
                        BookService.GetBookById(BooksFilePath);
                        break;
                    case "4":
                        BookService.ShowAllBooks(BooksFilePath);
                        break;
                    case "5":
                        BookService.ShowAllBooks(BooksFilePath);
                        BookService.BorrowBook(BooksFilePath);
                        break;
                    case "6":
                        BookService.ShowAllBooks(BooksFilePath);
                        BookService.ReturnBook(BooksFilePath);
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        Console.ReadKey();
                        break;
                }
            }
        }
        public static void DisplayMenu()
        {
            Console.WriteLine("1. Add Book");
            Console.WriteLine("2. Remove Book");
            Console.WriteLine("3. Get Book By Id");
            Console.WriteLine("4. Show All Books");
            Console.WriteLine("5. Borrow Book");
            Console.WriteLine("6. Return Book");
            Console.WriteLine("0. Exit");
        }
    }
    
}
