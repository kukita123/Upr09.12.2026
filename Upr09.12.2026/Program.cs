namespace Upr09._12._2026
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 9b
            ////Да се въведе цяло число 2<n<30. Да се въведат n реални числа и да се
            ////намери средноаритметичното на положителните от тях.

            //int n;
            //do
            //{
            //    Console.Write("Enter 2 < n < 30, n = ");
            //    n = int.Parse(Console.ReadLine());
            //}
            //while (n <= 2 || n >= 30);

            ////double sum = 0;
            ////int count = 0;
            ////for (int i = 0; i < n; i++)
            ////{
            ////    Console.Write($"Enter number {i + 1}: ");
            ////    double number = double.Parse(Console.ReadLine());

            ////    if(number > 0)
            ////    {
            ////        sum += number;
            ////        count++;
            ////    }
            ////}

            ////if(count > 0)
            ////{
            ////    double average = sum / count;
            ////    Console.WriteLine($"The average of positive numbers is: {average}");
            ////}
            ////else
            ////{
            ////    Console.WriteLine("No positive numbers were entered.");
            ////}



            ////Да се въведе цяло число 2<n<30. Да се въведат n реални числа и да се
            ////намери минималното и максималното от тях.

            ////int min = int.MaxValue;
            ////int max = int.MinValue;

            ////for (int i = 0; i < n; i++)
            ////{
            ////    Console.Write($"Enter number {i + 1}: ");
            ////    int number = int.Parse(Console.ReadLine());
            ////    if (number < min)
            ////    {
            ////        min = number;
            ////    }
            ////    if (number > max)
            ////    {
            ////        max = number;
            ////    }
            ////}
            ////Console.WriteLine($"The minimum number is: {min}");
            ////Console.WriteLine($"The maximum number is: {max}");


            ////Да се въведе цяло число 2<n<30. Да се въведат n реални числа и да се
            ////намери средноаритметичното на всички въведени числа. Да се въведат
            ////нови n реални числа и да се намери броя на тези от тях,
            ////които са по-големи от средноаритметичното на първите n числа.           

            //double sum = 0;
            //int count = 0;

            //for (int i = 0; i < n; i++)
            //{
            //    Console.Write($"Enter number {i + 1}: ");
            //    double number = double.Parse(Console.ReadLine());
            //    sum += number;
            //}  
            //double average = sum / n;

            //for(int i = 0; i < n; i++)
            //{
            //    Console.Write($"Enter number {i + 1}: ");
            //    double number = double.Parse(Console.ReadLine());
            //    if(number > average)
            //    {
            //        count++;
            //    }
            //}
            //Console.WriteLine($"The number of elements greater than the average is: {count}");

            ////Домашна работа: Да се въведе цяло число 2<n<30. Да се въведат n реални числа, да се намери
            ////максималното и да се преброи колко пъти се среща това число в редицата. 

            #endregion

            #region 9a
            //int k;
            //do
            //{
            //    Console.Write("Enter k > 0, k = ");
            //    k = int.Parse(Console.ReadLine());
            //}
            //while (k <= 0);

            //int sum = 0;
            //int product = 1;
            //for (int i = 1; i <= k; i++)
            //{
            //    sum += i;
            //    product *= i;
            //}
            //Console.WriteLine($"Sum: {sum}, Product: {product} ");

            //Да се въведе цяло число 2<n<30. Да се въведат n реални числа и да се
            //намери средноаритметичното на положителните от тях.

            //int n;
            //do
            //{
            //    Console.Write("Enter 2 < n < 30, n = ");
            //    n = int.Parse(Console.ReadLine());
            //}
            //while (n <= 2 || n >= 30);

            //int positiveCount = 0;
            //double sum = 0;

            //for (int i = 0; i < n; i++)
            //{
            //    Console.Write($"Enter number {i + 1}: ");
            //    double number = double.Parse(Console.ReadLine());
            //    if (number > 0)
            //    {
            //        sum += number;
            //        positiveCount++;
            //    }
            //}

            //if(positiveCount > 0)
            //{
            //    double average = sum / positiveCount;
            //    Console.WriteLine($"The average of positive numbers is: {Math.Round(average, 2)}");
            //}
            //else
            //{
            //    Console.WriteLine("No positive numbers were entered.");
            //}


            //Да се въведе цяло число 2<n<30. Да се въведат n цели числа и да се
            //намери минималното и максималното от тях.

            //int n;
            //do
            //{
            //    Console.Write("Enter 2 < n < 30, n = ");
            //    n = int.Parse(Console.ReadLine());
            //}
            //while (n <= 2 || n >= 30);

            //int min = int.MaxValue;
            //int max = int.MinValue;

            //for (int i = 1; i <= n; i++)
            //{
            //    Console.Write($"Enter number {i}: ");
            //    int number = int.Parse(Console.ReadLine());

            //    if (number < min)
            //    {
            //        min = number;
            //    }
            //    if (number > max)
            //    {
            //        max = number;
            //    }
            //}

            //Console.WriteLine($"The minimum number is: {min}");
            //Console.WriteLine($"The maximum number is: {max}");

            //Да се въведе цяло число 2<n<30. Да се въведат n реални числа и да се
            //намери средноаритметичното на всички въведени числа. Да се въведат
            //нови n реални числа и да се намери броя на тези от тях,
            //които са по-големи от средноаритметичното на първите n числа.

            int n;
            do
            {
                Console.Write("Enter 2 < n < 30, n = ");
                n = int.Parse(Console.ReadLine());
            }
            while (n <= 2 || n >= 30);

            double sum = 0;
            for (int i = 1; i <= n; i++)
            {
                Console.Write($"Enter number {i}: ");
                double number = double.Parse(Console.ReadLine());
                sum += number;
            }

            double average = sum / n;

            int countGreaterThanAverage = 0;
            for (int i = 1; i <= n; i++)
            {
                Console.Write($"Enter number {i}: ");
                double number = double.Parse(Console.ReadLine());
                if (number > average)
                {
                    countGreaterThanAverage++;
                }
            }

            Console.WriteLine($"The average is: {Math.Round(average, 2)}");
            Console.WriteLine($"The number of elements greater than the average is: {countGreaterThanAverage}");

            //Да се въведе цяло число 2<n<30. Да се въведат n реални числа, след коетода се намери
            //произведението на тези от тях, които са кратни на 7. Ако няма такива числа, да се изведе съобщение.

            //Домашна работа: Да се въведе цяло число 2<n<30. Да се въведат n реални числа, да се намери
            //максималното и да се преброи колко пъти се среща това число в редицата. 

            #endregion

        }
    }
}
