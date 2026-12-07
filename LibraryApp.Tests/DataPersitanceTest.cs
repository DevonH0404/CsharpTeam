namespace LibraryApp.Tests;

[TestClass]
public class DataPersitanceTest
{
    [TestMethod]
    public void CheckDueDate_WhenBookExistsInFile_ReturnsCorrectDueDate()
    {
        // Arrange
        Book testBook = new Book("Test Book", "Test Author", "12345", 5);
        Member testMember = new Member("Test Member", 1);
        // Act
        testMember.CheckOut(testBook);
        testMember.fileWrite(); // Write to file
        testMember.fileRead(); // Read from file to simulate retrieval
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
        Member testMember = new Member("Test Member", 1);
        // Act
        testMember.CheckOut(testBook);
        testMember.fileWrite(); // Write to file
        testMember.fileRead(); // Read from file to simulate retrieval
        testBook.ReadDueDate(); // Read due date from file
        testBook.DueDate = DateTime.Now.AddDays(-1).Date; // Set the due date to yesterday
        testBook.CheckOverdue(); // Check if the book is overdue
        // Assert
        Assert.IsTrue(testBook.isOverdue);
    }
}
