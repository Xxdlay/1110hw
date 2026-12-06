using System;
using System.IO;

namespace Homework
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Task 1
            Console.WriteLine("=== Task 1 ===");
            Console.Write("Enter file path to view: ");
            string viewPath = Console.ReadLine();
            FileViewer.ShowFile(viewPath);

            Console.WriteLine("==========");

            // Task 2
            Console.WriteLine("=== Task 2 ===");
            Console.Write("Enter array size: ");
            int size = int.Parse(Console.ReadLine());
            int[] userArray = new int[size];

            for (int i = 0; i < size; i++)
            {
                Console.Write($"Element [{i}]: ");
                userArray[i] = int.Parse(Console.ReadLine());
            }

            string arrayFile = "array_data.txt";
            ArrayFileManager.SaveToFile(arrayFile, userArray);
            int[] loadedArray = ArrayFileManager.LoadFromFile(arrayFile);

            Console.Write("Loaded array: ");
            for (int i = 0; i < loadedArray.Length; i++)
            {
                Console.Write(loadedArray[i] + " ");
            }
            Console.WriteLine();

            Console.WriteLine("==========");

            // Task 3
            Console.WriteLine("=== Task 3 ===");
            RandomNumberFileSplitter.GenerateAndSplit("even_numbers.txt", "odd_numbers.txt", 10000);

            Console.WriteLine("==========");

            // Task 4
            Console.WriteLine("=== Task 4 ===");
            Console.Write("Enter file path to search in: ");
            string searchPath = Console.ReadLine();
            Console.Write("Enter word to search: ");
            string word = Console.ReadLine();

            FileSearcher.SearchWord(searchPath, word);
            Console.WriteLine($"Occurrences count: {FileSearcher.CountOccurrences(searchPath, word)}");
            Console.WriteLine($"Reversed occurrences count: {FileSearcher.CountReversedOccurrences(searchPath, word)}");

            Console.WriteLine("==========");

            // Task 5
            Console.WriteLine("=== Task 5 ===");
            Console.Write("Enter file path for statistics: ");
            string statsPath = Console.ReadLine();
            FileStatistics.ShowStats(statsPath);
        }
    }
}