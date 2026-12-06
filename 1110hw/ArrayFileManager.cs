using System;
using System.IO;

namespace Homework
{
    internal class ArrayFileManager
    {
        public static void SaveToFile(string filePath, int[] array)
        {
            string[] lines = new string[array.Length];
            for (int i = 0; i < array.Length; i++)
            {
                lines[i] = array[i].ToString();
            }
            File.WriteAllLines(filePath, lines);
            Console.WriteLine($"Array saved to {filePath}");
        }

        public static int[] LoadFromFile(string filePath)
        {
            if (!File.Exists(filePath))
            {
                Console.WriteLine("Error: Array file not found.");
                return new int[0];
            }

            string[] lines = File.ReadAllLines(filePath);
            int[] result = new int[lines.Length];
            int count = 0;

            for (int i = 0; i < lines.Length; i++)
            {
                if (int.TryParse(lines[i].Trim(), out int number))
                {
                    result[count] = number;
                    count++;
                }
            }

            int[] trimmed = new int[count];
            for (int i = 0; i < count; i++)
            {
                trimmed[i] = result[i];
            }

            return trimmed;
        }
    }
}