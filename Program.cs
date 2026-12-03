namespace assignment_03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q01

            double[] prices = { 25.5, 40.0, 33.75 };
            Console.WriteLine(prices[1].ToString("F1"));

            #endregion

            #region Q02 

            int[,] shelfCopies = { { 3, 5 }, { 1, 4 } };
            Console.WriteLine(shelfCopies[1,0]);
            #endregion

            #region Q03

            void PrintWelcomeMessage()

            { Console.WriteLine("Welcome to the Library!"); }

            PrintWelcomeMessage();

            #endregion

            #region Q04

            void PrintBookTitle(string title)
            {
                Console.WriteLine("Book title: " + title);
            }

            PrintBookTitle("clean code");

            #endregion

            #region Q05

           void AddBonusPages(int pages)
           {
               pages += 50;
           }
            int Pages = 400;
            AddBonusPages(Pages);
            Console.WriteLine(Pages);

            //400, because I passed it by value not by reference so it will not change 

            #endregion

            #region Q06

            void ApplyDiscount(double[] Pricess)
            {
               Pricess[0] -= 5;
            }
            prices = new double[] { 25.5, 40.0 };

            ApplyDiscount(prices);
            Console.WriteLine(prices[0]);

            //it will change to 20.5 because array is reference type  

            #endregion

            #region Q07 

            int AddBonusPagess(ref int pages)
            {
                return pages += 50;
            }
           
            AddBonusPagess(ref Pages);
            Console.WriteLine(Pages);

            // it will change to 450, because I passed it by reference which means that the two variables refer to the same address 
            #endregion

            #region Q08 

            void ReplaceArray(ref double[] prices)
            {
                prices = new double[] { 10.0, 12.5, 15.0 };
            }
            ReplaceArray(ref prices);
            Console.WriteLine(prices.Length); //3 not 2 

            #endregion

            #region Q09 

            bool TryGetPrice(string title, out double price)
            {
                if (title == "Clean Code")
                {
                    price = 25.5;
                    return true;
                }
                else
                {
                    price = 0;
                    return false;
                }
            }
            bool res = TryGetPrice("Clean Code", out double price);
            if (res)
                Console.WriteLine(price);
            #endregion
            
            #region Q10 

            void PrintBookInfo(string title, int pages = 300)
            {
                Console.WriteLine($"title: {title} , pages: {pages}");
            }

            PrintBookInfo("read me");
            PrintBookInfo("above all", 500);
            #endregion

            #region Q11

            PrintBookInfo(pages: 650, title: "the secret");
            #endregion

            #region Q12 

            void PrintAllTitles(params string[] titles)
            {
                for (int i = 0; i < titles.Length; i++)
                {
                    Console.WriteLine(titles[i]);
                }
            }
            PrintAllTitles("medical", "historical", "mathematical");
            #endregion
        }
    }
}
