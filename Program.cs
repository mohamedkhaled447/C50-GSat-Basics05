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


















        }
    }
}
