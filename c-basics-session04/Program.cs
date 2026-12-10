using static System.Runtime.InteropServices.JavaScript.JSType;

namespace c_basics_session04
{
    internal class Program
    {
       /// static void PrintWelcomeMessage()
        ///{
          
         ///Console.WriteLine("Welcome to the Library!");
      /// }
       static void PrintBookTitle(string title)
    {
        Console.WriteLine("Book title: " + title);
    }
        static void Main(string[] args)
        {
            #region Q1
            // Create a one - dimensional array double[] prices with the values 25.5, 40.0, 33.75.Print
            //the second price(index 1).

            // double[] prices = { 25.5, 40.0, 33.75 };

            //Console.WriteLine(prices[1]);

            #endregion
            #region Q2
            //  Create a 2x2 multidimensional array int[,] shelfCopies where shelf 0 has 3, 5 copies and
            //shelf 1 has 1, 4 copies.Print the number of copies on shelf 1, slot 0.

            ///int[,] shelfCopies =
            /// {
            ///     { 3, 5 },
            ///    { 1, 4 }
            ///   };

            ///  Console.WriteLine(shelfCopies[1, 0]);

            #endregion
            #region Q3
            /// PrintWelcomeMessage();
            #endregion
            #region Q4
            PrintBookTitle("Clean Code");
            #endregion

            using System;

internal class Program
        {
            // ================= METHODS =================

            #region Q1
            static void AddBonusPages(int pages)
            {
                pages += 50;
            }
            #endregion

            #region Q2
            static void ApplyDiscount(double[] prices)
            {
                prices[0] -= 5;
            }
            #endregion

            #region Q3
            static void AddBonusPagesByRef(ref int pages)
            {
                pages += 50;
            }
            #endregion

            #region Q4
            static void ReplaceArray(ref double[] prices)
            {
                prices = new double[] { 10.0, 12.5, 15.0 };
            }
            #endregion

            #region Q5
            static bool TryGetPrice(string title, out double price)
            {
                if (title == "Clean Code")
                {
                    price = 25.5;
                    return true;
                }

                price = 0;
                return false;
            }
            #endregion


            static void Main(string[] args)
            {
                #region Q5 

                int pages = 400;

                AddBonusPages(pages);

                Console.WriteLine(pages);

                #endregion


                #region Q6

                double[] prices = { 25.5, 40.0 };

                ApplyDiscount(prices);

                Console.WriteLine(prices[0]);

                #endregion


                #region Q7

                int pages2 = 400;

                AddBonusPagesByRef(ref pages2);

                Console.WriteLine(pages2);

                #endregion


                #region Q8

                double[] prices2 = { 25.5, 40.0 };

                ReplaceArray(ref prices2);

                Console.WriteLine(prices2.Length);

                #endregion


                #region Q9

                bool result = TryGetPrice("Clean Code", out double price);

                Console.WriteLine(result);
                Console.WriteLine(price);

                #endregion

                #region Q6

                static void PrintBookInfo(string title, int pages = 300)
                {
                    Console.WriteLine("Title: " + title);
                    Console.WriteLine("Pages: " + pages);
                }

                // Inside Main
                PrintBookInfo("Clean Code");

                PrintBookInfo("Refactoring", 464);

                #endregion

            }
        }

    }
}
}
