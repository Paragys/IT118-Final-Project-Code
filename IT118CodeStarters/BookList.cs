
// Brenden and Kevin
using System;
using System.Collections.Generic;
using System.IO;

namespace IT118Project
{
    internal class Book
    {
        public int Id { get; private set; }
        public string Title { get; private set; }
        public string Author { get; private set; }
        public string Genre { get; private set; }
        public string ISBN { get; private set; }
        public int Pagecount { get; private set; }
        public bool IsCheckedOut { get; private set; }

        // Validates book format
        private string format;

        public string Format
        {
            get { return format; }
            private set
            {
                if (value != "Hardcover" &&
                    value != "Paperback" &&
                    value != "Ebook")
                {
                    throw new ArgumentException(
                        value + " is not a valid format. Must be Hardcover, Paperback, or Ebook.");
                }

                format = value;
            }
        }

        public Book(string title, string author, string genre,
                    string isbn, string format, int pagecount,
                    bool isCheckedOut, int id)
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

        // Loan period depends on book format
        public int DaysLent()
        { try {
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
        } catch (Exception ex)
        {
            Console.WriteLine("Error calculating loan period: " + ex.Message);
            return 0; // Return 0 days to indicate an error
        }
        }

        public override string ToString()
        { try {
            return "ID " + Id + ": " + Title + " by " + Author +
                   " (" + Genre + ")" +
                   " ISBN: " + ISBN +
                   " Format: " + Format +
                   " Page Count: " + Pagecount +
                   " Checked Out: " + IsCheckedOut;
        } catch (Exception ex)
        {
            Console.WriteLine("Error converting book to string: " + ex.Message);
            return "Error displaying book information.";
        }
        }
    }

    internal class Books
    {
        private List<Book> books = new List<Book>();

        // File used to save and load books
        private string filepath = "Read.csv";

        public void LoadSeedData()
{ try {
    // Check whether the CSV file contains anything 

    if (File.Exists(filepath))
    {
        LoadFromFile(filepath);
        return;
    }
    else {
    // If the file doesn't exist, create the original seed data
    books.Add(new Book("Naruto", "Kishimoto Masashi",
        "Manga", "978-1569319000", "Paperback", 192, false, 1));

    books.Add(new Book("One Piece", "Eiichiro Oda",
        "Manga", "978-1-56931-901-7", "Paperback", 281, false, 2));

    books.Add(new Book("Bleach", "Tite Kubo",
        "Manga", "978-1591164418", "Hardcover", 328, false, 3));

    // Save the seed data to CSV
    SaveToFile(filepath);}
} catch (Exception ex)
{ Console.WriteLine("Error loading seed data: " + ex.Message); } }

        // Add a book and save the file
        public void Add(Book book)
        {
            books.Add(book);
            SaveToFile(filepath);
        }

        // Generate the next available ID auto increamted
        public int GetNextId()
        { try {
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
        } catch (Exception ex)
        {
            Console.WriteLine("Error generating next ID: " + ex.Message);
            return -1; // Return an invalid ID to indicate failure
        }
        }

        // Find book using ID
        public Book FindById(int id)
        { try {
            foreach (Book b in books)
            {
                if (b.Id == id)
                {
                    return b;
                }
            }

            return null;
        } catch (Exception ex)
        {
            Console.WriteLine("Error finding book by ID: " + ex.Message);
            return null;
        }
        }

        // Display all books
        public void ListAll()
        { try {
            if (books.Count == 0)
            {
                Console.WriteLine("The book collection is empty.");
                return;
            }

            foreach (Book b in books)
            {
                Console.WriteLine(b);
            }
        } catch (Exception ex)
        {
            Console.WriteLine("Error displaying books: " + ex.Message);
        }
        }

        // Search books by title
        public void PrintMatches(string text)
        { try {
            int found = 0;

            foreach (Book checkedBook in books)
            {
                if (checkedBook.Title.Contains(
                    text, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine(checkedBook);
                    found++;
                }
            }

            if (found == 0)
            {
                Console.WriteLine("No matches for \"" + text + "\".");
            }
        } catch (Exception ex)
        {
            Console.WriteLine("Error searching for matches: " + ex.Message);
        }
        }

        // Display loan periods
        public void ListLoanPeriods()
        { try {
            if (books.Count == 0)
            {
                Console.WriteLine("The book collection is empty.");
                return;
            }

            foreach (Book b in books)
            {
                Console.WriteLine(
                    b.Title + " (" + b.Format + "): " +
                    b.DaysLent() + " day loan");
            }
        } catch (Exception ex)
        {
            Console.WriteLine("Error displaying loan periods: " + ex.Message);
        }
        }

        // Mark every book as lent/true
        public void MarkAllLent()
        {

            try
            {
                 foreach (Book b in books)
            {
                b.MarkLent();
            }

            SaveToFile(filepath);

            Console.WriteLine("All books have been marked as lent.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error saving to file: " + ex.Message);
            }
        }

        // Mark every book as returned/false
        public void MarkAllReturned()
        {
            try
            {
                foreach (Book b in books)
                {
                    b.MarkReturned();
                }

            SaveToFile(filepath);

            Console.WriteLine("All books have been marked as returned.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error saving to file: " + ex.Message);
            }
        }
        // Check out or return a book by title
        public void ToggleCheckOut(string title)
        { 
            try {
                List<Book> matches = new List<Book>();

            foreach (Book b in books)
            {
                if (b.Title.Equals(
                    title, StringComparison.OrdinalIgnoreCase))
                {
                    matches.Add(b);
                }
            }

            if (matches.Count == 0)
            {
                Console.WriteLine(
                    $"No book found with the title \"{title}\".");
                return;
            }

            Book selected = matches[0];
            
            // If duplicate titles exist, ask for the ID
            if (matches.Count > 1)
            {
                Console.WriteLine(
                    $"There are {matches.Count} books titled \"{title}\":");

                foreach (Book m in matches)
                {
                    Console.WriteLine(m);
                }

                selected = null;

                while (selected == null)
                {
                    int id = InputHelper.ReadInt(
                        "Enter the ID of the book: ", 0, int.MaxValue);

                    foreach (Book m in matches)
                    {
                        if (m.Id == id)
                        {
                            selected = m;
                            break;
                        }
                    }

                    if (selected == null)
                    {
                        Console.WriteLine("Invalid ID. Valid IDs for \"" +
                                          title + "\":");

                        foreach (Book m in matches)
                        {
                            Console.WriteLine(m);
                        }
                    }
                }
            }

            // Toggle the selected book
            if (selected.IsCheckedOut)
            {
                selected.MarkReturned();

                Console.WriteLine(
                    $"\"{selected.Title}\" (ID {selected.Id}) " +
                    "has been checked in (Available).");
            }
            else
            {
                selected.MarkLent();

                Console.WriteLine(
                    $"\"{selected.Title}\" (ID {selected.Id}) " +
                    "has been checked out (Lent).");
            }

            // Automatically update CSV
            SaveToFile(filepath);}
            catch (Exception ex)
            {
                Console.WriteLine("Error saving to file: " + ex.Message);
            }
        }

        // Remove a book using its ID
        public bool RemoveById(int id)
        {
            try {
            Book book = FindById(id);

            if (book != null)
            {
                books.Remove(book);

                // Update CSV after deleting the book
                SaveToFile(filepath);

                return true;
            }

            return false;
        }
            catch (Exception ex)
            {
                Console.WriteLine("Error saving to file: " + ex.Message);
                return false;
            }
        } 


        // Save all books to CSV
        public void SaveToFile(string filepath)
        { try {
            List<string> lines = new List<string>();

            foreach (Book b in books)
            {
                lines.Add(
                    $"{b.Title},{b.Author},{b.Genre},{b.ISBN}," +
                    $"{b.Format},{b.Pagecount},{b.IsCheckedOut},{b.Id}");
            }

            File.WriteAllLines(filepath, lines);

            Console.WriteLine(
                "Book collection saved to " + filepath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error saving to file: " + ex.Message);
        }
        }

        // Load books from CSV
        public void LoadFromFile(string filepath)
        { try {
            if (!File.Exists(filepath))
            {
                Console.WriteLine(
                    "File not found. Creating a new book collection.");

                SaveToFile(filepath);
                return;
            }

            List<Book> loaded = new List<Book>();

            foreach (string line in File.ReadAllLines(filepath))
            {
                //isNullorWhitespace == true if the string is null, empty, or consists only of white-space characters.
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                string[] parts = line.Split(',');

                if (parts.Length != 8)
                {
                    Console.WriteLine("Skipping invalid CSV line.");
                    continue;
                }

                loaded.Add(new Book(
                    parts[0],
                    parts[1],
                    parts[2],
                    parts[3],
                    parts[4],
                    int.TryParse(parts[5], out int pagecount) ? pagecount : 0,
                    bool.TryParse(parts[6], out bool isCheckedOut) ? isCheckedOut : false,
                    int.TryParse(parts[7], out int bookId) ? bookId : books.Count + 1
                ));
            }

            books = loaded;

            Console.WriteLine(
                $"Loaded {books.Count} book(s) from \"{filepath}\".");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error loading from file: " + ex.Message);
        }
    }
}

}