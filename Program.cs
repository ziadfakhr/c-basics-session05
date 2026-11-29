
namespace C__Basics_Session05
{
    enum Genre
    {
        Fiction,
        NonFiction,
        Science
    }

    class Book
    {
        // Question 1
        private string password = "secret";

        // Question 2
        internal int copiesInStock = 5;

        // Question 3
        public string Title;

        // Question 4
        public Genre Genre { get; set; }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Book book = new Book();

            #region Question 1

            // Console.WriteLine(book.password);
            // what : هيطلع ايرور (error) 
            // why : لان البرايفت بتمنع الاكسسيس برا الكلاس بتاعها ف مش هتشتغل في المين 

            #endregion

            // #####################

            #region Question 2

            Console.WriteLine(book.copiesInStock);
            // هيتنفذ الكومبايل لان الانتيرنال بتسمع للاكسسيس في الكلاس الخاص بيها واي كلاس في نفس المشروع

            #endregion

            // #####################

            #region Question 3

            book.Title = "C# Programming";
            Console.WriteLine(book.Title);

            #endregion

            // #####################

            #region Question 4

            book.Genre = Genre.Science;
            Console.WriteLine(book.Genre);

            #endregion

            // #####################

            #region Question 5

            Console.WriteLine((int)Genre.Fiction);
            Console.WriteLine((int)Genre.NonFiction);
            Console.WriteLine((int)Genre.Science);

            #endregion

            // #####################

            #region Question 6

            int genreNumber = 1;
            Genre genreFromNumber = (Genre)genreNumber;
            Console.WriteLine(genreFromNumber);

            #endregion

            // #####################

            #region Question 7

            Genre genre = Genre.Fiction;
            string genreString = genre.ToString();
            Console.WriteLine(genreString);

            #endregion

            // #####################

            #region Question 8

            string genreText = "Science";
            Genre parsedGenre = Enum.Parse<Genre>(genreText);
            Console.WriteLine(parsedGenre);

            #endregion

            // #####################

            #region Question 9

            string invalidGenreText = "Mystery";

            if (Enum.TryParse<Genre>(invalidGenreText, out Genre result))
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

