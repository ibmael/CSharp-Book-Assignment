using BookTask;

namespace TASK1ROUTE
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Task 1
            Book myBook = new Book("C# Fundamentals", 350);
            object objBook = myBook;
            Console.WriteLine($"Task 1: {objBook}");
            Console.WriteLine();
            #endregion
        }
    }
}
