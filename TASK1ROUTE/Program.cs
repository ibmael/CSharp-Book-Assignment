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
            #region Task 4
            try
            {
                int a = 10;
                int b = 0;
                int rresult = a / b;
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("Task 4: Cannot divide by zero");
            }
            finally
            {
                Console.WriteLine("Task 4: Done");
            }
            Console.WriteLine();
            #endregion
            #region Task 5
            int pags = 300;
            double doublePages = pags;
            Console.WriteLine($"Task 5: {doublePages}");
            Console.WriteLine();
            #endregion
            #region Task 6
            double price = 49.99;
            int PPrice = (int)price;
            Console.WriteLine($"Task 6: {PPrice}");
            Console.WriteLine();
            #endregion
            #region Task 7
            string pagesTxt = "464";
            int convertedPages = Convert.ToInt32(pagesTxt);
            Console.WriteLine($"Task 7: {convertedPages}");
            Console.WriteLine();
            #endregion
            #region Task 8
            string yearText = "2023";
            int year = int.Parse(yearText);
            Console.WriteLine($"Task 8 - Parse: {year}");

            string badText = "abc";
            bool isValid = int.TryParse(badText, out int result);
            if (!isValid)
            {
                Console.WriteLine("Task 8 - TryParse: Invalid number");
            }
            Console.WriteLine();
            #endregion
            #region Task 9
            int pages9 = 464;
            string pagesString = pages9.ToString();
            Console.WriteLine($"Task 9 - Value: {pagesString}");
            Console.WriteLine($"Task 9 - Type: {pagesString.GetType()}");
            Console.WriteLine();
            #endregion
            #region Task 10
            int copies = 100;
            object boxedCopies = copies;
            int unboxedCopies = (int)boxedCopies;
            Console.WriteLine($"Task 10 - Original: {copies}");
            Console.WriteLine($"Task 10 - Boxed: {boxedCopies}");
            Console.WriteLine($"Task 10 - Unboxed: {unboxedCopies}");
            Console.WriteLine();
            #endregion
            #region Task 11
            int? year11 = null;
            Console.WriteLine($"Task 11 - HasValue: {year11.HasValue}");
            year11 = 2023;
            Console.WriteLine($"Task 11 - Value: {year11.Value}");
            Console.WriteLine();
            #endregion
            #region Task 12
            string? reviewer = null;
            Console.WriteLine($"Task 12: {reviewer == null}");
            Console.WriteLine();
            #endregion
            #region Task 13
            Book? book13 = null;
            string? title = book13?.Title;
            Console.WriteLine($"Task 13: {title}");
            Console.WriteLine();
            #endregion
            #region Task 14
            string? title14 = null;
            string displayTitle = title14 ?? "Untitled";
            Console.WriteLine($"Task 14 - ?? : {displayTitle}");
            title14 ??= "Untitled";
            Console.WriteLine($"Task 14 - ??= : {title14}");
            Console.WriteLine();
            #endregion
        }
    }
}
