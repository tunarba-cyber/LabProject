using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labproject
{
    internal class Book
    {
        public Book(string name, string author, int stock)
        {
            Id = Guid.NewGuid();
            Name = name;
            Author = author;
            Stock = stock;
        }

        public Guid Id { get; init; }
        public string Name { get; set; }
        public string Author { get; set; }
        public int Stock { get; set; }
        public BookStatus Status { get; set; } = BookStatus.Available;
        public  void PrintInfo()
        {
            Console.WriteLine($"Id: {Id}");
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Author: {Author}");
            Console.WriteLine($"Stock: {Stock}");
            Console.WriteLine($"Status: {Status}");
        }
    }
}
