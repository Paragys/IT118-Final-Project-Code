//Brenden and Kevin
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace IT118Project
{
    internal class Book
    {
        public string Title { get; private set; }
        public string Author { get; private set; }
        public string Genre { get; private set; }
        public string ISBN { get; private set; }
        public string Format { get; private set; }
        public int Pagecount { get; private set; }
        public bool IsCheckedOut { get; private set; }

        public Book(string title, string author, string genre, string isbn, string format, int pagecount, bool isCheckedOut)
        {
            Title = title;
            Author = author;
            Genre = genre;
            ISBN = isbn;
            Format = format;
            Pagecount = pagecount;
            IsCheckedOut = isCheckedOut;
        }

  public void MarkLent()
{
    IsCheckedOut = true;
}

    public void MarkReturned()
    {
        IsCheckedOut = false;
    }

        public override string ToString()
        {
            return Title + " by " + Author + " (" + Genre + ")" + " ISBN: " + ISBN + " Format: "
                + Format + " Page Count: " + Pagecount + " Checked Out: " + IsCheckedOut;
        }
    }

    // EXAMPLE of a manager class that owns a collection (Chapter 6) and has
    // methods that loop and search (Chapters 4, 5, and 7).
    internal class Books
    {
        private List<Book> books = new List<Book>();

        // TODO (Part 1): Seed at least 3 records for your own scenario.
        public void LoadSeedData()
        {
            books.Add(new Book("Naruto", "Kishimoto Masashi", "Manga", "978-1569319000", "Paperback", 192, false));
            books.Add(new Book("One Piece", "Eiichiro Oda", "Manga", "978-1-56931-901-7", "Paperback", 281, false));
            books.Add(new Book("Bleach", "Tite Kubo", "Manga", "978-1591164418", "Hardcover", 328, false));
        }

        public void Add(Book book)
        {
            books.Add(book);
        }

        public void ListAll()
        {
            if (books.Count == 0)
            {
                Console.WriteLine("The book collection is empty.");
                return;
            }

            for (int i = 0; i < books.Count; i++)
            {
                
                Console.WriteLine((i + 1) + ". " + books[i]);
            }
        }

        public void PrintMatches(string text)
        {
            int found = 0;

            foreach (Book checkedBook in books)
            {
                if (checkedBook.Title.ToLower().Contains(text.ToLower()))
                {
                    Console.WriteLine(checkedBook);
                    found++;
                }
            }

            if (found == 0)
            {
                Console.WriteLine("No matches for \"" + text + "\".");
            }
        }

      

        public void MarkAllLent()
        {
            foreach (Book b in books)
            {
                b.MarkLent();
            }
            Console.WriteLine("All books have been marked as lent.");
        }

        public void MarkAllReturned()
        {
            foreach (Book b in books)
            {
                b.MarkReturned();
            }
            Console.WriteLine("All books have been marked as returned.");
        }

        public void ToggleCheckOut(string title)
        {
            foreach (Book b in books)
            {
                if (b.Title.ToLower() == title.ToLower())
                {
                    if (b.IsCheckedOut)
                    {
                        b.MarkReturned();
                        Console.WriteLine($"\"{b.Title}\" has been checked in (Available).");
                    }
                    else
                    {
                        b.MarkLent();
                        Console.WriteLine($"\"{b.Title}\" has been checked out (Lent).");
                    }
                    return;
                }
            }

            Console.WriteLine($"No book found with the title \"{title}\".");
        }

    }
}
