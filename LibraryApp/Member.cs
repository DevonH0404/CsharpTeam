using System;
using System.Collections.Generic;
using System.Text;
using System.Security.Cryptography;

namespace LibraryApp
{
    public class Member
    {
        // Private variables
        private string _name = "";
        private int _memberId;
        private List<Book> _checkedOutBooks = new();

        //private variables for password handling
        private string _salt;
        private string _hashedPassword;

        // Public variables
        public string Name { get { return _name; } set { _name = value; } }
        public int MemberId { get { return _memberId; } set { _memberId = value; } }
        public List<Book> CheckedOutBooks { get { return _checkedOutBooks; } set { _checkedOutBooks = value; } }
        public List<Book> ReservedBooks { get; set; } = new();
        public readonly string? Salt;
        public readonly string? HashedPassword;

        // Constructor
        public Member(string name, int memberId, string password)
        {
            // Invalid input handling
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name cannot be empty.", nameof(name));

            if (memberId <= 0)
                throw new ArgumentException("MemberId must be greater than zero.", nameof(memberId));

            // Assigning constructor values
            Name = name;
            MemberId = memberId;
            (string hash, string salt) = SetPassword(password);
            _hashedPassword = HashedPassword = hash;
            _salt = Salt = salt;
        }
        public void FileWrite()
        {
            using (StreamWriter writer = new StreamWriter("member.csv"))
            {
                foreach (var book in CheckedOutBooks)
                {
                    writer.WriteLine($"{_name},{book.Title},{book.Author},{DateTime.Now.Date},{book.Isbn}");
                }
            }
        }
        public void FileRead()
        {
            if (!File.Exists("member.csv"))
                return;

            using (StreamReader reader = new StreamReader("member.csv"))
            {
                string? line;
                while ((line = reader.ReadLine()) != null)
                {
                    var parts = line.Split(',');
                    if (parts.Length >= 4)
                    {
                        string name = parts[0];
                        string title = parts[1];
                        string author = parts[2];
                        string isbn = parts[4];
                        DateTime dueDate;
                        if (DateTime.TryParse(parts[3], out dueDate))
                        {
                            Book book = new Book(title, author, isbn);
                            book.DueDate = dueDate;
                            CheckedOutBooks.Add(book);
                        }
                    }
                }
            }
        }

        #region Check Out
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
        #endregion

        #region Return
        public void Return(Book book)
        {
            // Invalid return handling
            if (!CheckedOutBooks.Contains(book))
                throw new InvalidOperationException($"Member '{Name}' has not checked out the book '{book.Title}'.");
            // Remove book from List
            CheckedOutBooks.Remove(book);
        }
        #endregion

        #region Set Password
        private (string hash, string salt) SetPassword(string plainpassword)
        {
            if (string.IsNullOrWhiteSpace(plainpassword))
                throw new ArgumentException("Password cannot be empty.", nameof(plainpassword));
            else if (plainpassword.Length < 8)
                throw new ArgumentException("Password must be at least 8 characters long.", nameof(plainpassword));
            return PasswordHasher.Hash(plainpassword);
        }
        #endregion

        #region Verify Password
        public bool VerifyPassword(string plainpassword)
        {
            if (string.IsNullOrWhiteSpace(plainpassword))
                throw new ArgumentException("Password cannot be empty.", nameof(plainpassword));
            else if (plainpassword.Length < 8)
                throw new ArgumentException("Password must be at least 8 characters long.", nameof(plainpassword));
            return PasswordHasher.Verify(plainpassword, _hashedPassword, _salt);
        }
        #endregion
    }//end of Member
}//end of namespace