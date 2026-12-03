using System.Security;

namespace C50_GSat_Basics05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region
            //Q1.Add a private string password = "secret"; field to a Book class. Try to print it from Main
            //  (outside the class). What happens, and why?
            Book book = new Book();
            Console.WriteLine(book.Password);
            //'Book.password' is inaccessible due to its protection level
            //• Encapsulation: The private keyword enforces encapsulation by hiding internal data from outside classes.
            //• Scope Restriction: Because Main is outside the Book class,
            //it does not have permission to read or modify private members directly.
            #endregion
        }
    }

 
}
