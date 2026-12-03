using Microsoft.VisualBasic;
using System.Drawing;
using System.Security;

namespace C50_GSat_Basics05
{
    enum Genre { Fiction, NonFiction, Science };
    internal class Program
    {


        static void Main(string[] args)
        {
            #region
            //Q1.Add a private string password = "secret"; field to a Book class. Try to print it from Main
            //  (outside the class). What happens, and why?
            //Book book = new Book();
            //Console.WriteLine(book.Password);
            //'Book.password' is inaccessible due to its protection level
            //• Encapsulation: The private keyword enforces encapsulation by hiding internal data from outside classes.
            //• Scope Restriction: Because Main is outside the Book class,
            //it does not have permission to read or modify private members directly.
            #endregion

            #region
            //Q2.Add an internal int copiesInStock = 5; field to Book. Print it from Main. Does it compile? Why ?
            //Book book = new Book();
            //Console.WriteLine(book.copiesInStock);
            //• Internal Access: The internal keyword allows access to the member within the same assembly.
            //• Compilation: Yes, it compiles because Main is in the same assembly as the Book class.
            #endregion

            #region
            //Q3.Add a public string Title; field to Book. Set it and print it from Main.
            //Book book = new Book();
            //book.Title = "The Great Book";
            //Console.WriteLine(book.Title);
            #endregion
            #region
            //Q4.Declare an enum Genre { Fiction, NonFiction, Science }. Add a Genre property to Book,
            //assign it Genre.Science, and print it.
            //Book book = new Book();
            //book.BookGenre = Genre.Science;
            //Console.WriteLine(book.BookGenre);
            #endregion
            #region
            //Q5Using the Genre enum above, print the underlying int value of
            // Genre.Fiction, Genre.NonFiction, and Genre.Science by casting each to int
            //Console.WriteLine((int)Genre.Fiction);
            //Console.WriteLine((int)Genre.NonFiction);
            //Console.WriteLine((int)Genre.Science);
            #endregion

            #region
            //Q6.Given int genreNumber = 1;, cast it into a Genre value and print the result.
            //int genreNumber = 1;
            //Genre genre = (Genre)genreNumber;
            //Console.WriteLine(genre);
            #endregion

            #region
            //Q7.Given Genre genre = Genre.Fiction;, convert it into a string using ToString() and print it.
            //Genre genre = Genre.Fiction;
            //Console.WriteLine(genre.ToString());
            #endregion


            #region
            //Q8.Given string genreText = "Science";, convert it into a Genre value using Enum.Parse() and
            //print the result.

            //string genreText = "Science";
            //Genre parsedGenre = Enum.Parse<Genre>(genreText);
            //Console.WriteLine(parsedGenre);
            #endregion

            #region
            //Q9.Given string genreText = "Mystery"; (not a valid Genre value), use Enum.TryParse() to
            //attempt the conversion.Print "Unknown genre" if it fails.
            string genreText = "Mystery";

            if (Enum.TryParse<Genre>(genreText, out Genre result))
            {
                Console.WriteLine(result);
            }
            else
            {
                Console.WriteLine("Unknown genre");
            }
            #endregion

        }
    }


}
