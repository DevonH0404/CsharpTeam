using System;
using System.Collections.Generic;

namespace LibraryApp
{
    public class Member
    {
        // Private variables
        private string _name = "";
        private int _memberId;
        private List<Book> _checkedOutBooks = new();

        // Public variables
        public string Name { get { return _name; } set { _name = value; } }
        public int MemberId { get { return _memberId; } set { _memberId = value; } }
        public List<Book> CheckedOutBooks { get { return _checkedOutBooks; } set { _checkedOutBooks = value; } }

        // Constructor
        public Member(string name, int memberId)
        {
            // Invalid input handling
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name cannot be empty.", nameof(name));

            if (memberId <= 0)
                throw new ArgumentException("MemberId must be greater than zero.", nameof(memberId));

            // Assigning constructor values
            Name = name;
            MemberId = memberId;
        }

        // Methods
        public void CheckOut(Book book)
        {
            // Invalid checkout handling
            if (!book.IsAvailable)
                throw new InvalidOperationException($"No available copies of '{book.Title}' to check out.");

            if (CheckedOutBooks.Count >= 5)
                throw new InvalidOperationException($"Member '{Name}' has checked out the max amount of books");

            // Add book to List
            CheckedOutBooks.Add(book);

        }
        // Return
        public void Return(Book book)
        {
            // Invalid return handling
            if (!CheckedOutBooks.Contains(book))
                throw new InvalidOperationException($"Member '{Name}' has not checked out the book '{book.Title}'.");
            // Remove book from List
            CheckedOutBooks.Remove(book);
        }

        public void fileWrite()
        {
            using (StreamWriter writer = new StreamWriter("member.csv"))
            {
                foreach (var book in CheckedOutBooks)
                {
                    writer.WriteLine($"{_name},{book.Title},{book.Author},{DateTime.Now.Date}");
                }
            }
        }
        public void fileRead()
        {
            if (!File.Exists("member.csv"))
                return;
            using (StreamReader reader = new StreamReader("member.csv"))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    var parts = line.Split(',');
                    if (parts.Length == 4)
                    {
                        string memberName = parts[0];
                        string bookTitle = parts[1];
                        string bookAuthor = parts[2];                  
                        Book book = new Book(bookTitle, bookAuthor); 
                        CheckedOutBooks.Add(book);
                    }
                }
            }
        }
    }//end of Member
}//end of namespace