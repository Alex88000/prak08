using System;

namespace Practice07
{
    internal class Program
    {
        static int comparisons;
        static int swaps;

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            //Завдання 1
            Console.WriteLine("=== Завдання 1 ===");
            string[] articles = { "KB-4471", "MS-0912", "HD-2203", "KB-0058", "CB-1180", "MS-3307", "SSD-512" };
            FindArticle(articles, "KB-4471");   // перший
            FindArticle(articles, "SSD-512");   // останній
            FindArticle(articles, "XX-0000");   // відсутній

            //Завдання 2
            Console.WriteLine("\n=== Завдання 2 ===");
            double[] a = { 349.90, 87.50, 1249.00, 15.75, 612.30, 199.99 };
            double[] b = { 15.75, 87.50, 199.99, 349.90, 612.30, 1249.00 };
            double[] c = { 1249.00, 612.30, 349.90, 199.99, 87.50, 15.75 };
            Console.WriteLine("--- набір a ---");
            BubbleSortPrices((double[])a.Clone());
            Console.WriteLine("--- набір b ---");
            BubbleSortPrices((double[])b.Clone());
            Console.WriteLine("--- набір c ---");
            BubbleSortPrices((double[])c.Clone());
        }

        //Завдання 1
        static int FindArticle(string[] articles, string key)
        {
            comparisons = 0;
            for (int i = 0; i < articles.Length; i++)
            {
                comparisons++;
                if (articles[i] == key)
                {
                    Console.WriteLine($"Ключ {key}: індекс {i}, порівнянь {comparisons}");
                    return i;
                }
            }
            Console.WriteLine($"Ключ {key}: не знайдено (-1), порівнянь {comparisons}");
            return -1;
        }

        //Завдання 2
        static void BubbleSortPrices(double[] prices)
        {
            comparisons = 0;
            swaps = 0;
            int passes = 0;
            for (int pass = 1; pass < prices.Length; pass++)
            {
                passes++;
                bool swapped = false;
                for (int j = 0; j < prices.Length - pass; j++)
                {
                    comparisons++;
                    if (prices[j] > prices[j + 1])
                    {
                        double temp = prices[j];
                        prices[j] = prices[j + 1];
                        prices[j + 1] = temp;
                        swaps++;
                        swapped = true;
                    }
                }
                Console.WriteLine($"Прохід {pass}: " + string.Join(" ", prices));
                if (!swapped) break;
            }
            Console.WriteLine($"Проходів: {passes}, порівнянь: {comparisons}, обмінів: {swaps}");
        }
    }
}