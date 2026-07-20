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
            #region Task 2
            Book book2 = new Book("ASP.NET Core", 464);
            Console.WriteLine($"Task 2 - ToString: {book2.ToString()}");
            Console.WriteLine($"Task 2 - Equals: {book2.Equals(book2)}");
            Console.WriteLine($"Task 2 - GetHashCode: {book2.GetHashCode()}");
            Console.WriteLine($"Task 2 - GetType: {book2.GetType()}");
            Console.WriteLine();
            #endregion
            #region Task 3
            int pages = 464;
            Console.WriteLine($"Task 3: {pages}");
            Console.WriteLine();
            #endregion
        }
    }
}
