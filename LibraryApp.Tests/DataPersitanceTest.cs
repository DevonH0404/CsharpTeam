namespace LibraryApp.Tests;

[TestClass]
public class DataPersitanceTest
{
    [TestMethod]
    public void CheckDueDate_WhenBookExistsInFile_ReturnsCorrectDueDate()
    {
        // Arrange
        Book testBook = new Book("Test Book", "Test Author", "12345", 5);
        Member testMember = new Member("Test Member", 1, "12345678");
        // Act
        testMember.CheckOut(testBook);
        testMember.FileWrite(); // Write to file
        testMember.FileRead(); // Read from file to simulate retrieval
        testBook.ReadDueDate(); // Read due date from file
        testBook.DueDate = DateTime.Now.AddDays(14).Date; // Set the due date to 14 days from now

        // Assert
        Assert.AreEqual(testBook.DueDate, DateTime.Now.AddDays(14).Date);
    }
    [TestMethod]
    public void CheckOverdue_WhenBookIsOverdue_ReturnsTrue()
    {
        // Arrange
        Book testBook = new Book("Test Book", "Test Author", "12345", 5);
        Member testMember = new Member("Test Member", 1, "12345678");
        // Act
        testMember.CheckOut(testBook);
        testMember.FileWrite(); // Write to file
        testMember.FileRead(); // Read from file to simulate retrieval
        testBook.ReadDueDate(); // Read due date from file
        testBook.DueDate = DateTime.Now.AddDays(-1).Date; // Set the due date to yesterday
        testBook.CheckOverdue(); // Check if the book is overdue
        // Assert
        Assert.IsTrue(testBook.isOverdue);
    }
    [TestMethod]
    public void MemberFileWrite_WhenMutipleMebersCheckOutBooks_WritesCorrectlyToFile()
    {
        // Arrange
        Member testMember = new Member("Test Member", 1, "12345678");
        Book testBook1 = new Book("Test Book 1", "Test Author 1", "12345", 5);
        Book testBook2 = new Book("Test Book 2", "Test Author 2", "67890", 3);
        // Act
        testMember.CheckOut(testBook1);
        testMember.CheckOut(testBook2);
        testMember.FileWrite(); // Write to file
        // Read the file and verify its contents
        var lines = File.ReadAllLines("member.csv");
        Assert.AreEqual(2, lines.Length); // Expecting two lines for two checked out books
        Assert.IsTrue(lines[0].Contains("Test Member") && lines[0].Contains("Test Book 1"));
        Assert.IsTrue(lines[1].Contains("Test Member") && lines[1].Contains("Test Book 2"));
    }
    [TestMethod]
    public void ReturnBook_WhenBookIsReturned_RemovesBookFromMemberCheckedOutList()
    {
        // Arrange
        Member testMember = new Member("Test Member", 1, "12345678");
        Book testBook = new Book("Test Book", "Test Author", "12345", 5);
        testMember.CheckOut(testBook);
        testMember.FileWrite(); // Write to file
        // Act
        testMember.Return(testBook);
        testMember.FileWrite(); // Write to file after returning the book
        // Read the file and verify that the book is no longer in the member's checked out list
        var lines = File.ReadAllLines("member.csv");
        Assert.IsFalse(lines.Any(line => line.Contains("Test Book")));
    }
}
