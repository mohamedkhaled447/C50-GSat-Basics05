namespace C50_GSat_Basics05
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Question 1
            // Add a private string password = "secret"; field to a Book class. Try to print it from Main (outside the class). What happens, and why?
            Book book1 = new Book();
            // Console.WriteLine(book1.password);
            #endregion


            #region Question 2
            // Add an internal int copiesInStock = 5; field to Book. Print it from Main. Does it compile? Why?
            Book book2 = new Book();
            Console.WriteLine(book2.copiesInStock);
            #endregion



            #region Question 3
            // Add a public string Title; field to Book. Set it and print it from Main.
            Book book3 = new Book();
            book3.Title = "Clean Code";
            Console.WriteLine(book3.Title);
            #endregion



            #region Question 4
            // Declare an enum Genre { Fiction, NonFiction, Science }. Add a Genre property to Book, assign it Genre.Science, and print it.
            Book book4 = new Book();
            book4.Genre = Genre.Science;
            Console.WriteLine(book4.Genre);
            #endregion


            #region Question 5
            // Using the Genre enum above, print the underlying int value of Genre.Fiction, Genre.NonFiction, and Genre.Science by casting each to int.
            Console.WriteLine((int)Genre.Fiction);
            Console.WriteLine((int)Genre.NonFiction);
            Console.WriteLine((int)Genre.Science);
            #endregion



            #region Question 6
            // Given int genreNumber = 1;, cast it into a Genre value and print the result.
            int genreNumber = 1;
            Genre genreFromInt = (Genre)genreNumber;
            Console.WriteLine(genreFromInt);
            #endregion


            #region Question 7
            // Given Genre genre = Genre.Fiction;, convert it into a string using ToString() and print it.
            Genre genre = Genre.Fiction;
            string genreAsString = genre.ToString();
            Console.WriteLine(genreAsString);
            #endregion


            #region Question 8
            // Given string genreText = "Science";, convert it into a Genre value using Enum.Parse() and print the result.
            string genreText = "Science";
            Genre parsedGenre = (Genre)Enum.Parse(typeof(Genre), genreText);
            Console.WriteLine(parsedGenre);
            #endregion



            #region Question 9
            // Given string genreText = "Mystery"; (not a valid Genre value), use Enum.TryParse() to attempt the conversion. Print "Unknown genre" if it fails.
            string genreText = "Mystery";
            if (Enum.TryParse(genreText, out Genre tryParsedGenre))
            {
                Console.WriteLine(tryParsedGenre);
            }
            else
            {
                Console.WriteLine("Unknown genre");
            }
            #endregion












        }
    }
}
