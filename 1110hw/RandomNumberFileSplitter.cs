using System;
using System.IO;

namespace Homework
{
    internal class RandomNumberFileSplitter
    {
        public static void GenerateAndSplit(string evenPath, string oddPath, int totalCount)
        {
            Random rnd = new Random();
            int[] evens = new int[totalCount];
            int[] odds = new int[totalCount];
            int evenCount = 0;
            int oddCount = 0;

            for (int i = 0; i < totalCount; i++)
            {
                int num = rnd.Next(-10000, 10001);
                if (num % 2 == 0)
                {
                    evens[evenCount] = num;
                    evenCount++;
                }
                else
                {
                    odds[oddCount] = num;
                    oddCount++;
                }
            }

            WriteNumbersToFile(evenPath, evens, evenCount);
            WriteNumbersToFile(oddPath, odds, oddCount);

            Console.WriteLine($"Even file ({evenPath}): {evenCount} numbers, size: {new FileInfo(evenPath).Length} bytes");
            Console.WriteLine($"Odd file ({oddPath}): {oddCount} numbers, size: {new FileInfo(oddPath).Length} bytes");
        }

        private static void WriteNumbersToFile(string path, int[] source, int count)
        {
            string[] lines = new string[count];
            for (int i = 0; i < count; i++)
            {
                lines[i] = source[i].ToString();
            }
            File.WriteAllLines(path, lines);
        }
    }
}