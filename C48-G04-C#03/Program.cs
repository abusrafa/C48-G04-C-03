namespace C48_G04_C_03
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Question 1

            //1. Given int pages = 464; and bool isAvailable = true;, print "You can borrow this book"
            //only if pages is greater than 300 and isAvailable is true. Use the && operator.
            Console.WriteLine("Question 1");

            int pages = 464;
            bool isAvailable = true;
            if (pages > 300 && isAvailable)
            {
                Console.WriteLine("You can borrow this book");
            }

            Console.WriteLine("-----------------");

            #endregion

            #region Question 2

            //2. Given string title = "Refactoring";, write a switch statement that prints "Great choice!" if the title is "Clean Code",
            //"Nice pick!" if it's "Refactoring", and "Never heard of it" for anything else.
            Console.WriteLine("Question 2");

            string title = "Refactoring";
            switch (title)
            {
                case "Clean Code":
                    Console.WriteLine("Great choice!");
                    break;
                case "Refactoring":
                    Console.WriteLine("Nice pick!");
                    break;
                default:
                    Console.WriteLine("Never heard of it");
                    break;
            }

            Console.WriteLine("--------------------");

            #endregion

            #region Question 3
            //3. Given int pages = 464;, use the ternary operator to store "Long Book" or "Short Book" into 
            //a variable sizeLabel (same rule as question 6: long if pages > 300).
            Console.WriteLine("Question 3");

            int pages3 = 464;

            string sizeLabel = (pages3 > 300) ? "Long Book" : "Short Book";

            Console.WriteLine(sizeLabel);

            Console.WriteLine("--------------------");

            #endregion

            #region Question 4
            //4. Given string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };,
            //use a for loop to print each book with its position number, like 1. Clean Code.

            Console.WriteLine("Question 4");

            string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };

            for (int i = 0; i < books.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {books[i]}");
            }

            Console.WriteLine("-------------------");
            #endregion

            #region Question 5
            //5. Using the same books array, use a while loop to print every book title.

            Console.WriteLine("Question 5");
            int index = 0;

            while (index < books.Length)
            {
                Console.WriteLine(books[index]);
                index++;
            }

            Console.WriteLine("--------------------");

            #endregion

            #region Question 6
            //6. Write a do-while loop that prints "Checking book..." exactly 3 times.

            Console.WriteLine("Question 6");

            int count = 0;

            do
            {
                Console.WriteLine($"Checking book ....");
                count++;
            }
            while (count < 3);




            #endregion

            #region Question 7
            //7. Using the same books array, use a foreach loop to print every book title.


            Console.WriteLine("Question 7");

            foreach (string bookTitle in books)
            {

                Console.WriteLine(bookTitle);

            }


            #endregion

            #region Question 8
            //8. Using the same books array, loop through it and print each title,
            //but stop completely (break) once you reach "Refactoring".

            Console.WriteLine("Question 8");

            foreach (string bookTitle in books)
            {
                if (bookTitle == "Refactoring")
                {
                    break;
                }

                Console.WriteLine(bookTitle);
            }

            #endregion

            #region Question 9
            //9. Using the same books array, print every title except "The Pragmatic Programmer" (skip it with continue,
            //don't stop the loop).

            Console.WriteLine("Question 9");

            foreach (string bookTitle in books)
            {
                if (bookTitle == "The Pragmatic Programmer")
                {
                    continue;
                }

                Console.WriteLine(bookTitle);
            }


            #endregion

            #region Question 10
            //10. Write a method PrintFirstBook() that prints the first book in the books array. If the array is empty,
            //use return to exit the method early instead of printing anything.

            Console.WriteLine("Question 10");

            PrintFirstBook(books);


            #endregion

        }

        static void PrintFirstBook(string[] books)
        {

            if (books == null || books.Length == 0)
            {
                return;
            }
            Console.WriteLine($"the first book is:{books[0]}");
        }

    }
}
