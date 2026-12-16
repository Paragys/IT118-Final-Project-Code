//Brenden and Kevin
using System;
using System.Collections.Generic;
using System.IO;

namespace IT118Project
{
    internal class Book
    {
        public int Id { get; private set; }   // ID of the book, unique for each book in the collection- autoincremented Easier for lookup the right one
        public string Title { get; private set; }
        public string Author { get; private set; }
        public string Genre { get; private set; }
        public string ISBN { get; private set; }
        public int Pagecount { get; private set; }
        public bool IsCheckedOut { get; private set; }

        // Validated at creation time; accepts only three values (Paperback, Hardcover, Ebook)

        private string format;
        public string Format
        {
         get { return format; }
         private set
         {
            if (value != "Hardcover" && value != "Paperback" && value != "Ebook")
         {
            throw new ArgumentException(value + " is not a valid format. Must be Hardcover, Paperback, or Ebook.");
        }
             format = value;
         }
            }

        public Book(string title, string author, string genre, string isbn, string format,
                    int pagecount, bool isCheckedOut, int id)
        {
            Id = id;               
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

        // Result depends on format (switch)
        public int DaysLent()
        {
            switch (Format)
            {
                case "Paperback":
                    return 14;
                case "Hardcover":
                    return 21;
                case "Ebook":
                    return 7;
                default:
                    return 7;
            }
        }

        public override string ToString()
        {
            return "ID " + Id + ": " + Title + " by " + Author + " (" + Genre + ")" + " ISBN: " + ISBN
                + " Format: " + Format + " Page Count: " + Pagecount + " Checked Out: " + IsCheckedOut;
        }
    }

    internal class Books
    {
        private List<Book> books = new List<Book>();

        public void LoadSeedData()
        {
            books.Add(new Book("Naruto", "Kishimoto Masashi", "Manga", "978-1569319000", "Paperback", 192, false, 1));
            books.Add(new Book("One Piece", "Eiichiro Oda", "Manga", "978-1-56931-901-7", "Paperback", 281, false, 2));
            books.Add(new Book("Bleach", "Tite Kubo", "Manga", "978-1591164418", "Hardcover", 328, false, 3));
        }

        public void Add(Book book)
        {
            books.Add(book);
        }

        public int GetNextId()
        {
            int nextId = 1;
            foreach (Book b in books)
            {
                if (b.Id >= nextId)
                {
                    nextId = b.Id + 1;
                }
            }
            if (nextId == int.MaxValue)
            {
                throw new InvalidOperationException("No more IDs available.");
            }
            return nextId;
        
        }

        public Book? FindById(int id)
        {
            foreach (Book b in books)
            {
                if (b.Id == id)
                {
                    return b;
                }
            }
            return null;
        }
        

        public void ListAll()
        {
            if (books.Count == 0)
            {
                Console.WriteLine("The book collection is empty.");
                return;
            }

            foreach (Book b in books)
            {
                Console.WriteLine(b);   // ToString now includes the ID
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

        // Loops the whole list and calls the format-dependent method
        public void ListLoanPeriods()
        {
            if (books.Count == 0)
            {
                Console.WriteLine("The book collection is empty.");
                return;
            }

            foreach (Book b in books)
            {
                Console.WriteLine(b.Title + " (" + b.Format + "): " + b.DaysLent() + " day loan");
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
    // Collect every book with this title
    List<Book> matches = new List<Book>();
    foreach (Book b in books)
    {
        if (b.Title.ToLower() == title.ToLower())
        {
            matches.Add(b);
        }
    }

    if (matches.Count == 0)
    {
        Console.WriteLine($"No book found with the title \"{title}\".");
        return;
    }

    Book selected = matches[0];

    // Duplicates: ask for the ID
    if (matches.Count > 1)
    {
        Console.WriteLine($"There are {matches.Count} books titled \"{title}\":");
        foreach (Book m in matches)
        {
            Console.WriteLine(m);
        }

        selected = null;
        while (selected == null)
        {
            int id = InputHelper.ReadInt("Enter the ID of the book: ", 0, int.MaxValue);

            foreach (Book m in matches)
            {
                if (m.Id == id)
                {
                    selected = m;
                }
            }

            if (selected == null)
            {
                Console.WriteLine("Invalid ID. Valid IDs for \"" + title + "\":");
                foreach (Book m in matches)
                {
                    Console.WriteLine(m);   // ToString shows the ID and book info
                }
            }
        }
    }

    // Toggle the chosen book
    if (selected.IsCheckedOut)
    {
        selected.MarkReturned();
        Console.WriteLine($"\"{selected.Title}\" (ID {selected.Id}) has been checked in (Available).");
    }
    else
    {
        selected.MarkLent();
        Console.WriteLine($"\"{selected.Title}\" (ID {selected.Id}) has been checked out (Lent).");
    }
}

    
    public bool RemoveById(int id)
{
    foreach (Book b in books)
    {
        if (b.Id == id)
        {
            books.Remove(b);
            return true;    // removed
        }
    }
    return false;           // no book with that ID
}
    
    public void SaveToFile(string filepath)
        {
            List<string> lines = new List<string>();
            foreach (Book b in books)
            {
                lines.Add($"{b.Title},{b.Author},{b.Genre},{b.ISBN},{b.Format},{b.Pagecount},{b.IsCheckedOut},{b.Id}");
            }
            File.WriteAllLines(filePath, lines);      
        }

    public void LoadFromFile(string filepath)
        {
            List<Book> loaded = new List<Book>();
            foreach (string line in File.ReadAllLines(filePath))
            {
                string[] parts = line.Split(',');
                loaded.Add(new Book(parts[0], parts[1], parts[2], parts[3], parts[4], int.Parse(parts[5]), bool.Parse(parts[6]), int.Parse(parts[7])));
            }
            books = loaded;
            Console.WriteLine($"Loaded books.Count book(s) from {filePath}.");
        }
    }
}
