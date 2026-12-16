//Brenden and Kevin
using System;

namespace IT118Project
{
    // STARTER FILE. This program already runs. It uses a made-up "Student roster"
    // as a worked example. Replace the example with your own scenario:
    //   A. Campus Library Desk   B. Food Truck Ordering   C. Pet Adoption Shelter
    internal class Program
    {
        static void Main(string[] args)
        {
            // TODO (Part 1): Rename StudentRoster to your own manager class
            // (for example Library, FoodTruck, or Shelter).
            Books roster = new Books();
            roster.LoadSeedData();

            bool running = true;
            while (running)
            {
                ShowMenu();
                int choice = InputHelper.ReadInt("Choose an option: ", 0, 11);

                switch (choice)
                {
                    case 1:
                        roster.ListAll();
                        break;
                    case 2:
                        AddBook(roster);
                        break;
                    case 3:
                        SearchBooks(roster);
                        break;
                    case 4:
                        CheckInOutBook(roster);
                        break;
                    case 5:
                        roster.MarkAllLent();
                        break;
                    case 6:
                        roster.MarkAllReturned();
                        break;
                    case 7:
                        Console.WriteLine("Remove a book by ID.");
                        int id = InputHelper.ReadInt("Enter the ID of the book to remove: ", 0, int.MaxValue);
                        if (roster.RemoveById(id))
                        {
                            Console.WriteLine("Book removed successfully.");
                        }
                        else
                        {
                            Console.WriteLine("No book found with that ID.");
                        }
                        break;
                    case 8:
                        roster.ListLoanPeriods();
                        break;
                    case 9:
                        FindBookById(roster);
                        break;
                    case 10:
                        roster.SaveToFile("books.csv");
                        break;
                    case 11:
                        roster.LoadFromFile("books.csv");
                        break;
                    case 0:
                        running = false;
                        break;
                }

                Console.WriteLine();
            }

            Console.WriteLine("Signing out.");
        }

        static void ShowMenu()
        {
            Console.WriteLine("=== Library ===");
            Console.WriteLine("1. Show available books");
            Console.WriteLine("2. Add book");
            Console.WriteLine("3. Search by title");
            Console.WriteLine("4. Check in / check out book");
            Console.WriteLine("5. Mark all books as lent");
            Console.WriteLine("6. Mark all books as returned");
            Console.WriteLine("7. Remove book by ID");
            Console.WriteLine("8. Show loan periods");
            Console.WriteLine("9. Search by ID");
            Console.WriteLine("10. Save library to file");
            Console.WriteLine("11. Load library from file");
            Console.WriteLine("0. Exit");
        }

        static void AddBook(Books roster)
        {
            string title = InputHelper.ReadText("Title: ");
            string author = InputHelper.ReadText("Author: ");
            string genre = InputHelper.ReadText("Genre: ");
            string isbn = InputHelper.ReadText("ISBN: ");
            Console.WriteLine("Format: 1. Hardcover  2. Paperback  3. Ebook  4. Other");
             int formatChoice = InputHelper.ReadInt("Pick a format: ", 1, 4);

            string format;
            
             switch (formatChoice)
            {
              case 1:
              format = "Hardcover";
              break;
              case 2:
              format = "Paperback";
             break;
            case 3:
            format = "Ebook";
            break;
            default:
            format = "Other";
            break;
    }
            int pagecount = InputHelper.ReadInt("Page Count: ", 0, int.MaxValue);
            
            int id = roster.GetNextId();
            try
            {
              roster.Add(new Book(title, author, genre, isbn, format, pagecount, false, id));
              Console.WriteLine("Added " + title + " with ID " + id + ".");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Could not add book: " + ex.Message);
            }
    }
        
    
       
        static void SearchBooks(Books roster)
        {
            string text = InputHelper.ReadText("Search for: ");
            roster.PrintMatches(text);
        }

        static void CheckInOutBook(Books roster)
        {
            string title = InputHelper.ReadText("Enter the book title to check in/out: ");
            roster.ToggleCheckOut(title);
        
    }

    static void FindBookById(Books roster)
        {
            int id = InputHelper.ReadInt("Enter book ID: ", 1, int.MaxValue);
            Book? found = roster.FindById(id);

            if (found == null)
            {
                Console.WriteLine("No book found with ID " + id + ".");
            }
            else
            {
                Console.WriteLine(found);
                Console.WriteLine("Loan period: " + found.DaysLent() + " days");
            }
        }

        
    }
}
